using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        bool solidBuildings=>ContactOptions.SolidBuildings;

        static void ContactToggle(ref int next,int bit,string key){
            bool selected=(next&bit)!=0;
            bool changed=GUILayout.Toggle(selected,Texts.T(key),GUILayout.ExpandWidth(true));
            if(changed!=selected)next^=bit;
        }

        void StoreContacts(int settings){
            ContactOptions.Flags=settings;
            if(!solidBuildings)solids.Clear();
            if(!ContactOptions.SolidTrees)treeContacts.ClearSolids();
            PlayerPrefs.SetInt(Preference+"contactFlags",ContactOptions.Flags);
            PlayerPrefs.Save();
        }

        void ContactPanel(){
            int previous=ContactOptions.Flags,next=previous;
            GUILayout.Label(Texts.T("contact.default"));
            GUILayout.Space(6);
            GUILayout.BeginHorizontal();
            GUILayout.Label(Texts.T("contact.solid"));
            GUILayout.FlexibleSpace();
            GUILayout.Label(Texts.T("Colliders")+"  "+(solids.Count+treeContacts.SolidCount)+"    ≤ 50 m/s");
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            ContactToggle(ref next,ContactOptions.Buildings,"contact.structures");
            ContactToggle(ref next,ContactOptions.Trees,"contact.trunks");
            GUILayout.EndHorizontal();
            GUILayout.Label(Texts.T("contact.risk"));
            GUILayout.Space(10);
            GUILayout.Label(Texts.T("contact.tough"));
            GUILayout.Label(Texts.T("contact.resist"));
            GUILayout.BeginHorizontal();
            ContactToggle(ref next,ContactOptions.ResistStructures,"contact.structures");
            ContactToggle(ref next,ContactOptions.ResistTrees,"contact.trunks");
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            ContactToggle(ref next,ContactOptions.ResistRoads,"contact.roads");
            ContactToggle(ref next,ContactOptions.ResistVehicles,"contact.vehicles");
            GUILayout.EndHorizontal();
            GUILayout.Space(12);
            if(GUILayout.Button(Texts.T("contact.reset")))next=0;
            if(previous!=next)StoreContacts(next);
        }
    }
}
