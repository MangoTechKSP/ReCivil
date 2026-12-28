using System;
using UnityEngine;

namespace ReCivil {
    internal static class Habitats {
        public sealed class Stop {
            public readonly string Key;
            public readonly double Lat,Lon;
            public Stop(string key,double lat,double lon){Key=key;Lat=lat;Lon=lon;}
        }
        public static readonly Stop[] Views={
            new Stop("wild.yellowstone",44.66,-110.46),
            new Stop("wild.alaska",65,-147),
            new Stop("wild.sweden",58.44,15.18),
            new Stop("wild.plains",40.27,-103.69),
            new Stop("wild.amazon",-2.48,-62.12),
            new Stop("wild.borneo",-1.5,115),
            new Stop("wild.mara",-1.47,35.02),
            new Stop("wild.kalahari",-24.2,20.1),
            new Stop("wild.sahara",23.4,13),
            new Stop("wild.nara",34.685,135.843),
            new Stop("wild.australia",-34.8,149.9),
            new Stop("wild.cedar",47.9,-122.9),
        };
        public static bool Rural(Grid grid,PlaceBook book){
            // The catalog includes independent landmark destinations. Protect those too.
            foreach(var place in book.All){
                if(place.City!=null || Math.Abs(place.Lat-grid.Lat)>.16)continue;
                if(grid.Local(place.Lat,place.Lon).sqrMagnitude<12000*12000)return false;
            }
            return true;
        }
    }

    public sealed partial class Flight {
        bool viewList;
        void NatureViews(){
            if(GUILayout.Button((viewList?"−  ":"+  ")+Texts.T("nature.stops")))viewList=!viewList;
            if(!viewList)return;
            GUILayout.Label(Texts.T("nature.hint"),dim);
            for(int i=0;i<Habitats.Views.Length;i++){
                if(i%2==0)GUILayout.BeginHorizontal();
                var point=Habitats.Views[i];
                if(GUILayout.Button(Texts.T(point.Key))){
                    SetCoords(point.Lat,point.Lon);
                    heightText="180";easeDown=false;
                    viewList=false;scroll=Vector2.zero;
                }
                if(i%2==1 || i==Habitats.Views.Length-1)GUILayout.EndHorizontal();
            }
        }
    }
}
