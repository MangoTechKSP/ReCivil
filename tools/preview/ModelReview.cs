using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using ReCivil;
using UnityEngine;
using Graphics=System.Drawing.Graphics;

// CPU-only orthographic sheets for individual model inspection. The layout uses
// a single common projection in each cell. No KSP player or graphics device.
static class ModelReview {
    static string managed;
    static int Main(string[] args){
        managed=args[0];
        AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{
            string file=Path.Combine(managed,new AssemblyName(e.Name).Name+".dll");
            return File.Exists(file)?Assembly.LoadFrom(file):null;
        };
        try{Run();return 0;}catch(Exception e){Console.WriteLine(e);return 1;}
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Run(){
        int checks=0,largest=0;
        long near=0,distant=0;
        string largestId="";
        const int columns=8,rows=9,page=columns*rows;
        using(var report=new StreamWriter("audit.tsv")){
            report.WriteLine("id\tname\tnear\tfar\theight\tradius\tdegenerate");
            for(int start=0;start<Landmark.All.Length;start+=page){
                using(var img=new Bitmap(columns*182,rows*183+40))
                using(var g=Graphics.FromImage(img))
                using(var font=new Font("Segoe UI",10,FontStyle.Regular,GraphicsUnit.Pixel))
                using(var head=new Font("Segoe UI",17,FontStyle.Bold,GraphicsUnit.Pixel)){
                    g.Clear(System.Drawing.Color.White);
                    g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                    g.DrawString("ReCivil     /     Geometry inspection     /     "+(start/page+1).ToString("00")+
                        "      ·      Individual scale, vertex colors only",head,Brushes.DarkSlateGray,6,7);
                    for(int j=0;j<page && start+j<Landmark.All.Length;j++){
                        var mark=Landmark.All[start+j];
                        var m=new Batch();var glass=new Batch();var far=new Batch();
                        new Landmark(m,Vector3.zero,mark,false,glass).Build();
                        new Landmark(far,Vector3.zero,mark,true).Build();
                        float low=0,high=0,r=0;
                        int degenerate=0;
                        foreach(var b in new[]{m,glass}){
                            foreach(var p in b.V){
                                if(!(p.sqrMagnitude<3e7f))throw new Exception("Bad vertex "+mark.Id);
                                high=Math.Max(high,p.y);low=Math.Min(low,p.y);
                                r=Math.Max(r,(float)Math.Sqrt(p.x*p.x+p.z*p.z));
                            }
                            for(int k=0;k<b.Triangles*3;k+=3){
                                var a=b.V[b.Index(k)];var c=b.V[b.Index(k+1)];var d=b.V[b.Index(k+2)];
                                if(Vector3.Cross(c-a,d-a).sqrMagnitude<1e-11f)degenerate++;
                            }
                        }
                        int count=m.Triangles+glass.Triangles;
                        if(Math.Abs(high-mark.Height)>=1 || far.Triangles==0 || (Landmark.UsesReducedMeshBudget(mark) &&
                            (count>16000 || far.Triangles>5000 || far.Triangles>count || Math.Abs(far.V.Max(p=>p.y)-mark.Height)>=1)))
                            throw new Exception("Out of range "+mark.Id+" / "+count+" near / "+far.Triangles+" far / "+high+" m");
                        if(count>largest){largest=count;largestId=mark.Id;}
                        near+=count;distant+=far.Triangles;checks++;
                        report.WriteLine("{0}\t{1}\t{2}\t{3}\t{4:F2}\t{5:F2}\t{6}",mark.Id,mark.Name,count,far.Triangles,high,r,degenerate);
                        int x=j%columns*182,y=j/columns*183+39;
                        GeometrySheet.Project(g,x+3,y,mark.Id,28,20,(high+low)*.5f,
                            Math.Max(r*2.15,(high-low)*.96+r*.71)*1.07,m,glass);
                        string label=(start+j+1)+"  "+mark.Name;
                        if(label.Length>31)label=label.Substring(0,30)+"…";
                        g.DrawString(label,font,Brushes.DarkSlateGray,x+4,y+161);
                    }
                    img.Save("models-"+(start/page+1).ToString("00")+".png",ImageFormat.Png);
                }
                report.Flush();
                Console.WriteLine("Checked "+checks+" of "+Landmark.All.Length);
            }
        }
        Console.WriteLine("PASS "+checks+" models, "+near+" near, "+distant+" far. Largest "+largestId+" "+largest);
    }
}
