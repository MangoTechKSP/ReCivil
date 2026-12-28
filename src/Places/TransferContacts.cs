namespace ReCivil
{
    internal static class TransferContacts
    {
        // A teleport is discontinuous. Stock KSP and KSPCommunityFixes use a
        // skipped sample to seed lastPos at the new location before linecasting.
        internal static void Reset(Vessel v)
        {
            if(!v || !v.loaded)return;
            foreach(var part in v.parts)
            {
                if(!part)continue;
                var sweep=part.collisionEnhancer;
                if(!sweep)sweep=part.GetComponent<CollisionEnhancer>();
                if(sweep && sweep.framesToSkip<1)sweep.framesToSkip=1;
            }
        }
    }
}
