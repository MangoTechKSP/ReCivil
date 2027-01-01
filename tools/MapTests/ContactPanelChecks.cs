#if CONTACT_PANEL_TEST
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace UnityEngine {
    internal static class PlayerPrefs {
        public static int Value,Saves;
        public static void SetInt(string key,int n){
            if(key!="test-contactFlags")throw new Exception(key);
            Value=n;
        }
        public static void Save(){Saves++;}
    }
    internal static class GUILayout {
        internal static readonly List<string> Commands=new List<string>();
        internal static int Click,Position,Depth;
        internal static void Reset(int click){
            Commands.Clear();Click=click;Position=Depth=0;
        }
        public static void Label(string label){Commands.Add("text\t"+label);}
        public static void BeginHorizontal(){Depth++;Commands.Add("row");}
        public static void EndHorizontal(){Depth--;Commands.Add("end");}
        public static void Space(float px){Commands.Add("gap\t"+px);}
        public static void FlexibleSpace(){Commands.Add("spring");}
        public static bool ExpandWidth(bool enabled)=>enabled;
        public static bool Toggle(bool enabled,string label,bool expand){
            Commands.Add((enabled?"on":"off")+"\t"+label);
            return ++Position==Click?!enabled:enabled;
        }
        public static bool Button(string label){
            Commands.Add("button\t"+label);
            return ++Position==Click;
        }
    }
}
namespace ReCivil {
    public sealed partial class Flight {
        const string Preference="test-";
        sealed class Pool {
            public int Count{get;private set;}=2;
            public int SolidCount=>Count;
            public void Clear(){Count=0;}
            public void ClearSolids(){Clear();}
        }
        readonly Pool solids=new Pool(),treeContacts=new Pool();
        static void Check(bool value,string id){if(!value)throw new Exception(id);}
        public static void Main(string[] args){
            Check(ContactOptions.Flags==0,"fresh install");
            foreach(int invalid in new[]{int.MinValue,-1,64,256,int.MaxValue}){
                ContactOptions.Flags=invalid;
                Check(ContactOptions.Flags==0,"invalid saved value");
            }
            int checks=0;
            foreach(string lang in Texts.Codes){
                Texts.Load(args[0],lang);
                for(int bits=0;bits<64;bits++){
                    ContactOptions.Flags=bits;
                    Check(ContactOptions.StrongVehicles==((bits&32)!=0) && ContactOptions.StrongTrees==((bits&8)!=0)
                        && ContactOptions.StrongRoads==((bits&16)!=0) && ContactOptions.StrongBuildings==((bits&4)!=0)
                        && ContactOptions.SolidTrees==((bits&2)!=0) && ContactOptions.SolidBuildings==((bits&1)!=0),"switch mapping");
                    foreach(float hp in new[]{130f,2400f,50000f,125000f}){
                        bool tough=(bits&4)!=0;
                        Check(ContactOptions.StructuralWork(18,hp)==(tough?0:18),"graze");
                        Check((ContactOptions.StructuralWork(hp,hp)==hp)==!tough,"threshold");
                        Check(ContactOptions.StructuralWork(hp*6,hp)>=hp,"fatal");
                    }
                    for(int click=0;click<=7;click++){
                        var view=new Flight();
                        ContactOptions.Flags=bits;
                        if(!ContactOptions.SolidBuildings)view.solids.Clear();
                        if(!ContactOptions.SolidTrees)view.treeContacts.ClearSolids();
                        int saves=PlayerPrefs.Saves;
                        GUILayout.Reset(click);
                        view.ContactPanel();
                        int next=click==0?bits:click==7?0:bits^(1<<(click-1));
                        Check(GUILayout.Position==7 && GUILayout.Depth==0,"layout");
                        Check(next==ContactOptions.Flags,"result");
                        if(bits==next)Check(PlayerPrefs.Saves==saves,"steady state write");
                        else {
                            Check(PlayerPrefs.Saves==saves+1 && PlayerPrefs.Value==next,"persistence");
                            if((next&1)==0)Check(view.solids.Count==0,"building contacts after disabling");
                            if((next&2)==0)Check(view.treeContacts.SolidCount==0,"tree contacts after disabling");
                        }
                        Check(!GUILayout.Commands.Any(s=>s.Contains("contact.")),"missing translation "+lang);
                        if(click==0 && bits==0 && args.Length>1){
                            var labels=new[]{"City","Nature","Cache","Sites","launch.imagery","Site editor","browse.title","launch.title","contact.title",
                                "Toolbar button","Realign terrain","Save & close"}.Select(Texts.T);
                            File.WriteAllLines(Path.Combine(args[1],lang+".tsv"),
                                new[]{string.Join("\t",labels)}.Concat(GUILayout.Commands));
                        }
                        checks++;
                    }
                }
            }
            Console.WriteLine("PASS "+checks+" collision panel combinations, light and heavy impacts, cleanup and saved values.");
        }
    }
}
#endif
