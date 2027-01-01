using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace ReCivil {
    public sealed partial class Batch {
        // One descriptor block per terminal under construction. Set up the
        // attributes on the worker. The other three streams reuse the original
        // positions, normals and damage IDs, including the last partial page.
        public sealed class Transfer : IDisposable {
            [StructLayout(LayoutKind.Sequential,Pack=4)]
            internal struct Finish {
                public Color32 Tint;
                public Vector2 Tex,Surface;
            }
            internal struct Span {
                internal int First,Count,Index,Length;
                internal Bounds Bounds;
            }
            public sealed class Prepared {
                internal readonly Batch Model;
                internal readonly Finish[] Material;
                internal readonly Vector2[] Mask;
                internal readonly Span[] Spans;
                internal readonly int[] Relative;
                public int Parts=>Spans.Length;
                public Prepared(Batch model){
                    if(model==null || model.V.Count==0 || model.indices.Count==0)
                        throw new ArgumentException("Cannot stream an empty mesh");
                    Model=model;
                    int count=model.V.Count;
                    Material=new Finish[count];
                    Mask=model.sections??new Vector2[count];
                    // Face and Tri append their vertices in draw order. Cut only
                    // between primitives, never between the two halves of a quad.
                    var chunks=new System.Collections.Generic.List<Span>();
                    var ix=model.indices;
                    // Copy the index list once, then rebase each range in
                    // place. Keep the original indices for damage and retries.
                    if(count>PartSize)Relative=ix.ToArray();
                    var points=model.V;
                    var colours=model.colours;
                    var uv=model.uv;
                    var surface=model.paramsUV;
                    int v=0,k=0;
                    while(v<count){
                        int first=v,start=k;
                        while(k<ix.Count && v-first<PartSize){
                            if(ix[k]!=v)throw new InvalidOperationException("Non-contiguous terminal primitive");
                            bool quad=k+3<ix.Count && ix[k+3]==v;
                            int size=quad?4:3;
                            if(v-first+size>PartSize)break;
                            v+=size;
                            k+=quad?6:3;
                        }
                        if(first==v || v>count || k>ix.Count)
                            throw new InvalidOperationException("Incomplete terminal primitive");
                        if(first!=0)
                            for(int j=start;j<k;j++)Relative[j]-=first;
                        var min=points[first];var max=min;
                        // Avoid temporary Vector3 returns on the Mono worker.
                        for(int j=first;j<v;j++){
                            var p=points[j];
                            if(p.x<min.x)min.x=p.x;else if(p.x>max.x)max.x=p.x;
                            if(p.y<min.y)min.y=p.y;else if(p.y>max.y)max.y=p.y;
                            if(p.z<min.z)min.z=p.z;else if(p.z>max.z)max.z=p.z;
                            Material[j].Tint=colours[j];
                            Material[j].Tex=uv[j];
                            Material[j].Surface=surface[j];
                        }
                        var bounds=new Bounds();
                        bounds.SetMinMax(min,max);
                        chunks.Add(new Span{First=first,Count=v-first,Index=start,Length=k-start,Bounds=bounds});
                    }
                    if(k!=ix.Count)throw new InvalidOperationException("Unreferenced terminal indices");
                    Spans=chunks.ToArray();
                }
            }
            static readonly VertexAttributeDescriptor[] Layout={
                new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,3,0),
                new VertexAttributeDescriptor(VertexAttribute.Normal,VertexAttributeFormat.Float32,3,1),
                new VertexAttributeDescriptor(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4,2),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,2,2),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord1,VertexAttributeFormat.Float32,2,2),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord2,VertexAttributeFormat.Float32,2,3)
            };
            // Page size is the amount of work per update, never a mesh limit.
            public const int PageSize=32768;
            public const int IndexPage=PageSize*12;
            const MeshUpdateFlags Flags=MeshUpdateFlags.DontRecalculateBounds;
            // Unity clears each native allocation up front. Group several
            // upload pages per renderer to keep that cost off a single frame.
            public const int PartSize=PageSize*4;
            Mesh[] pages;
            Prepared source;
            int cursor,index,part;
            string title;
            public bool Active=>source!=null;

            public void Begin(Prepared plan,string name){
                if(Active)throw new InvalidOperationException("An upload is already in progress");
                if(plan==null)throw new ArgumentNullException(nameof(plan));
                title=name;
                pages=new Mesh[plan.Parts];
                source=plan;
                part=cursor=index=0;
            }

            // Publish the entire group together. A rejected or obsolete build
            // releases completed parts as well as the part currently filling.
            public Mesh[] Step(bool keepReadable=false){
                if(source==null)throw new InvalidOperationException("No upload in progress");
                var b=source.Model;
                var span=source.Spans[part];
                var target=pages[part];
                if(!target){
                    pages[part]=target=new Mesh{name=title};
                    target.SetVertexBufferParams(span.Count,Layout);
                    target.SetIndexBufferParams(span.Length,IndexFormat.UInt32);
                    return null;
                }
                if(cursor<span.Count){
                    int count=Math.Min(PageSize,span.Count-cursor);
                    int first=span.First+cursor;
                    target.SetVertexBufferData(b.V,first,cursor,count,0,Flags);
                    target.SetVertexBufferData(b.Normals,first,cursor,count,1,Flags);
                    target.SetVertexBufferData(source.Material,first,cursor,count,2,Flags);
                    target.SetVertexBufferData(source.Mask,first,cursor,count,3,Flags);
                    cursor+=count;
                    return null;
                }
                if(index<span.Length){
                    int count=Math.Min(IndexPage,span.Length-index);
                    if(source.Relative!=null)
                        target.SetIndexBufferData(source.Relative,span.Index+index,index,count,Flags);
                    else target.SetIndexBufferData(b.indices,index,index,count,Flags);
                    index+=count;
                    return null;
                }
                target.subMeshCount=1;
                var descriptor=new SubMeshDescriptor(0,index,MeshTopology.Triangles){
                    bounds=span.Bounds,firstVertex=0,vertexCount=cursor
                };
                target.SetSubMesh(0,descriptor,Flags);
                target.bounds=span.Bounds;
                if(!keepReadable)target.UploadMeshData(true);
                cursor=index=0;
                if(++part<pages.Length)return null;
                var ready=pages;
                pages=null;source=null;title=null;
                return ready;
            }

            // A catalogue-only airport can be disposed without ever uploading
            // a mesh. Keep native calls out of that path in offline checks.
            [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
            static void ReleasePages(Mesh[] pending){
                foreach(var target in pending)if(target){
                    if(Application.isPlaying)UnityEngine.Object.Destroy(target);
                    else UnityEngine.Object.DestroyImmediate(target);
                }
            }

            public void Cancel(){
                if(pages!=null)ReleasePages(pages);
                pages=null;source=null;title=null;
            }

            public void Dispose(){Cancel();}
        }
    }
}
