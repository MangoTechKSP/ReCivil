using System;
using UnityEngine;

public static class KscVegetationTest {
    public static void Run(ComputeShader f){
        int k=f.FindKernel("ExcludeKsc");
        using(var src=new ComputeBuffer(4,32,ComputeBufferType.Append))
        using(var dst=new ComputeBuffer(4,32,ComputeBufferType.Append))
        using(var count=new ComputeBuffer(1,4,ComputeBufferType.Raw)){
            var p=new float[32];
            for(int i=0;i<4;i++)p[i*8+3]=p[i*8+4]=p[i*8+5]=1;
            p[1]=2100;p[8]=1505;p[16]=1520;p[24]=4000;
            var pos=new Vector3(617,-40,710);
            var rot=Quaternion.Euler(59,-133,81);
            src.SetData(p);src.SetCounterValue(4);
            f.SetBuffer(k,"Candidates",src);f.SetBuffer(k,"Kept",dst);f.SetBuffer(k,"Counter",count);
            f.SetInt("GroupsX",1);f.SetInt("Capacity",4);f.SetFloat("Crown",9);
            f.SetMatrix("QuadToWorld",Matrix4x4.TRS(pos,rot,Vector3.one));f.SetVector("SiteUp",rot*Vector3.up);
            for(int pass=0;pass<2;pass++){
                var site=pos+rot*Vector3.right*(pass*4000);
                f.SetVector("Site",new Vector4(site.x,site.y,site.z,1500));
                dst.SetCounterValue(0);ComputeBuffer.CopyCount(src,count,0);
                f.Dispatch(k,1,1,1);ComputeBuffer.CopyCount(dst,count,0);
                var num=new int[1];count.GetData(num);
                if(num[0]!=2+pass)throw new Exception("KSC canopy clearance or switching");
            }
        }
        Debug.Log("ReCivil KSC rotated site, canopy boundary and relocation passed");
    }
}
