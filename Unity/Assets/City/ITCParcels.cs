using System.Collections.Generic;
using UnityEngine;
namespace ReCivil {
    public sealed partial class District {
        static bool NorthITCPlot(Mark l)=>l.Id=="SHOneITC" || l.Id=="SHTwoITC";
        static bool ITCPlot(Mark l){
            return l.Id=="SHITCA" || l.Id=="SHITCB" || l.Id=="SHITCAndaz" || l.Id=="SHITCMall";
        }
        // All four anchors lie in tile 13718/6696. Sample a common datum for
        // the three neighbouring frontages and the public shopping podium.
        float? itcGround;
        float ITCGrade(){
            if(!itcGround.HasValue) {
                var b=G.Local(31.195169,121.429121);
                var east=new Vector2(.905779f,.423751f);
                var z=new Vector2(-east.y,east.x);
                float top=G.H(b);
                foreach(var p in new[]{new Vector2(-84,-2),new Vector2(110.47f,0),new Vector2(180,10),
                    new Vector2(31,83),new Vector2(130,90),new Vector2(190,136)})
                    top=Mathf.Max(top,G.H(b+east*p.x+z*p.y));
                itcGround=top;
            }
            return itcGround.Value;
        }
        bool ReserveITC(Mark l,Vector2 p){
            if(!ITCPlot(l) && !NorthITCPlot(l))return false;
            var east=new Vector2(Mathf.Cos(l.Angle),Mathf.Sin(l.Angle));
            var north=new Vector2(-east.y,east.x);
            void Parcel(float x,float z,float halfW,float halfD){
                var centre=p+east*x+north*z;
                reservations.Add(new SitePlan(centre,l.Angle,0,null,new Vector2(halfW,halfD)));
                if(G.Distant)return;
                var a=east*(halfW+.43f);var b=north*(halfD+.43f);
                Fill(new List<List<Vector2>>{new List<Vector2>{centre-a+b,centre+a+b,centre+a-b,centre-a-b}},Block);
            }
            switch(l.Id){
                case "SHOneITC":
                    Parcel(-2,0,63,41.4f);Parcel(-41,-38.1f,19,10.6f);break;
                case "SHTwoITC":
                    Parcel(1,17.6f,16.6f,12.45f);Parcel(0,-10,19.25f,17.6f);
                    Parcel(18,16.6f,5.3f,8.9f);break;
                case "SHITCA":Parcel(0,0,29,31.3f);break;
                case "SHITCB":Parcel(0,0,33,35.3f);break;
                case "SHITCAndaz":Parcel(0,-5,28,26.4f);Parcel(36.8f,5.4f,13.1f,11.5f);break;
                case "SHITCMall":
                    // Individual blocks avoid removing the adjoining residences
                    // and the school across Hongqiao Road.
                    Parcel(-72.82f,-88.87f,23.62f,42.4f);
                    Parcel(50.4f,-83.9f,35.8f,49.7f);
                    Parcel(-89.1f,-7.1f,46.5f,38.1f);
                    Parcel(17.2f,-5.2f,77.5f,41.7f);
                    Parcel(3.1f,55.5f,76.8f,21.6f);
                    Parcel(97.1f,12,24.8f,62.6f);
                    break;
            }
            return true;
        }
    }
}
