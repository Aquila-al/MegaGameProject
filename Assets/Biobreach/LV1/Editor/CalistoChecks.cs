using UnityEditor;
using UnityEngine;
namespace Biobreach.LV1.EditorTools
{
    public static class CalistoChecks
    {
        static void Expect(bool value,string label)
        {
            if(!value)throw new System.Exception("Gesture test failed: "+label);
        }
        [MenuItem("BIOBREACH/LV1/Test CALISTO reload")]
        public static void Check()
        {
            var bag=new Inventory();bag.Reset(0);
            var g=new ReloadGesture();
            Expect(g.Sample(bag,0,true,true,false,10)==0 && g.State==PullState.Full,"full");
            bag.Fire();
            g.Sample(bag,1,true,true,false,0);
            Expect(g.Sample(bag,3,false,true,false,0)==0,"hold");
            Expect(g.Sample(bag,4,false,false,true,0)==0,"tap");
            g.Sample(bag,5,true,true,false,1);
            Expect(g.Sample(bag,5.21f,false,true,false,1)==-1,"slow");
            Expect(g.Sample(bag,5.35f,false,true,false,8)==0,"one penalty");
            g.Sample(bag,6,true,true,false,1);
            Expect(g.Sample(bag,6.06f,false,false,true,1)==-1,"short");
            g.Sample(bag,7,true,true,false,2);
            Expect(g.Sample(bag,7.08f,false,true,false,4)==1 && bag.Reload(),"fast");
            Expect(g.Sample(bag,7.09f,false,true,false,1)==0,"one reload");
            bag.Advance(2);
            Expect(bag.Current.Loaded==12 && bag.Current.Reserve==71,"transfer");
            bag.Fire();bag.Current.Reserve=0;
            Expect(g.Sample(bag,10,true,true,false,7)==0 && g.State==PullState.Empty,"empty");
            Debug.Log("CALISTO gesture checks passed");
        }
    }
}
