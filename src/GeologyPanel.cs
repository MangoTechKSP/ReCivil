using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        GeologyScene geology;
        void StartGeology(Shader shader){
            geology=new GeologyScene(shader){
                Parks=Read("geoParks",1)!=0,Ash=Read("geoAsh",1)!=0
            };
        }
        void SaveGeology(){
            if(geology==null)return;
            PlayerPrefs.SetInt(Preference+"geoParks",geology.Parks?1:0);
            PlayerPrefs.SetInt(Preference+"geoAsh",geology.Ash?1:0);
        }
        void GeoDestination(Geology.Site s){
            if(!GUILayout.Button(s.Kind==4?s.Name:Texts.T("geo."+s.Name)))return;
            if(s.Kind==Geology.SummitKind)SetCoords(s.Lat-.0145,s.Lon-.0245);
            else SetCoords(s.Lat-(s.Kind==0?.011:s.Kind==4?.022:0),s.Lon);
            heightText=s.Kind==Geology.SummitKind?"1700":s.Kind==0?"620":s.Kind==4?"2150":s.Kind==1?"440":"150";
            easeDown=false;orientation=false;navigation.Select(6);
        }
        void GeologyControls(){
            if(geology==null)return;
            GUILayout.Space(6);
            geology.Parks=GUILayout.Toggle(geology.Parks,Texts.T("geo.parks"));
            if(natureRows.Landmarks){
                GUILayout.BeginHorizontal();
                GeoDestination(Geology.Parks[0]);GeoDestination(Geology.Parks[1]);
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                GeoDestination(Geology.Parks[2]);GeoDestination(Geology.Parks[3]);
                GUILayout.EndHorizontal();
                GeoDestination(Geology.Parks[4]);
            }
            geology.Ash=GUILayout.Toggle(geology.Ash,Texts.T("geo.ash"));
            if(!geology.Ash)geology.Preview=false;
            if(!natureRows.Ash)return;
            bool preview=GUILayout.Toggle(geology.Preview,Texts.T("geo.preview"));
            geology.Preview=geology.Ash && preview;
            var ut=Planetarium.GetUniversalTime();
            var e=geology.Forecast(ut);
            GUILayout.BeginHorizontal();
            if(natureRows.Forecast){
                bool now=ut>=e.Start;
                double hours=((now?e.End:e.Start)-ut)/3600;
                GUILayout.Label(Texts.T(now?"geo.active":"geo.next",Math.Ceiling(hours)));
            }
            GeoDestination(e.Vent);
            GUILayout.EndHorizontal();
        }
    }
}
