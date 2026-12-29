namespace ReCivil {
    // IMGUI allocates controls on Layout. A mouse event must finish drawing
    // exactly the page that owned the click, including its window dimensions.
    internal sealed class PanelRoute {
        internal const int Count=8;
        internal int Page {get;private set;}
        internal bool Languages {get;private set;}
        internal bool Coordinates {get;private set;}
        internal bool UsesDirectory=>!Languages && (Page==7 || Page==6 && !Coordinates);
        internal int Width=>Page>=6 && !Languages?894:618;
        internal int Height=>(Page==6 || Page==7) && !Languages?772:542;
        int target=-1;
        bool overlay,pendingCoordinates;
        string locale;

        internal void Select(int page){
            if((uint)page>=Count)return;
            target=page;overlay=pendingCoordinates=false;locale=null;
        }
        internal void EditCoordinates(){
            Select(6);pendingCoordinates=true;
        }
        internal void ToggleLanguages(){
            target=Page;overlay=!Languages;pendingCoordinates=Coordinates;locale=null;
        }
        internal void Choose(string code){
            Select(Page);pendingCoordinates=Coordinates;locale=code;
        }
        internal bool Layout(out string selected){
            selected=locale;
            if(target<0)return false;
            Page=target;Languages=overlay;Coordinates=pendingCoordinates;
            target=-1;locale=null;
            return true;
        }
        internal void Close(){
            target=-1;Languages=overlay=Coordinates=pendingCoordinates=false;locale=null;
        }
        // External callers expect the new position state synchronously.
        internal void Open(int page){
            Close();Page=page;
        }
    }

    // Freeze only the presence of rows. Their values remain live. A click
    // that disables an entire group must still finish its current event.
    internal struct NatureRows {
        internal readonly bool Contacts,Taxi,Landmarks,Ash,Forecast,Plants,Forest,Counts,Reflections;
        internal NatureRows(bool visible,bool deck,bool parks,bool ash,bool preview,bool plants,
                            bool forest,bool active,bool reflections,bool lite){
            Contacts=visible;Taxi=visible && deck;
            Landmarks=parks;Ash=ash;Forecast=ash && !preview;
            Plants=plants;Forest=plants && forest;Counts=plants && active;
            Reflections=reflections && !lite;
        }
    }
}
