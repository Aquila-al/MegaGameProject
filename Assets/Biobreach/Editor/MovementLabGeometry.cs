using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Biobreach.Weapons;

namespace Biobreach.EditorTools
{
    internal static class MovementLabGeometry
    {
        const string Materials = "Assets/Biobreach/Materials/MovementLab/";
        static Material floor, dark, cyan, orange, pale, red, blue;
        static Transform group;

        internal static void Build()
        {
            floor = Mat("Floor", new Color(.095f,.13f,.16f));
            dark = Mat("Obstacles", new Color(.17f,.23f,.27f));
            cyan = Mat("Cyan", new Color(.08f,.75f,.78f), true);
            orange = Mat("Orange", new Color(.97f,.46f,.10f), true);
            pale = Mat("Markings", new Color(.48f,.64f,.67f));
            red = Mat("Targets", new Color(.75f,.19f,.14f));
            blue = Mat("WallBlue", new Color(.13f,.28f,.42f));
            Group("00 | Arena");
            Box("Floor", 0,-.5f,3, 82,1,62,floor);
            Box("West perimeter",-41,2,3,1,4,62,dark);
            Box("East perimeter",41,2,3,1,4,62,dark);
            Box("South perimeter",0,2,-28,82,4,1,dark);
            Box("North perimeter",0,2,34,82,4,1,dark);
            for (int x=-39;x<=39;x+=6)
            {
                Trim("North top",x,4.02f,33.5f,4,.07f,.25f,cyan);
                Trim("South top",x,4.02f,-27.5f,4,.07f,.25f,cyan);
            }
            for (int x=-36;x<=36;x+=4) Trim("Grid longitudinal",x,.014f,3,.035f,.015f,60,pale);
            for (int z=-25;z<=32;z+=4) Trim("Grid transverse",0,.014f,z,80,.015f,.035f,pale);
            Trim("Spawn circle stripe",0,.025f,-23,6,.03f,.25f,cyan);
            Sign("BIOBREACH / MOVEMENT LAB\nT - RESET POSITION     FOLLOW THE LANES",0,3.8f,-19,.23f);

            Group("01 | Sprint and dash");
            Sign("01  SPRINT + DASH\nSHIFT / Q",-13,3,-17,.2f);
            for(int i=0;i<8;i++) Trim("Distance " + i,-13,.025f,-16+i*3,5,.035f,.12f,i%2==0?cyan:pale);
            Box("Dash hurdle A",-13,.45f,-5,3,.9f,.65f,dark);
            Trim("Hurdle edge A",-13,.91f,-5,3,.04f,.65f,orange);
            Box("Dash hurdle B",-13,.7f,4,3,1.4f,.65f,dark);
            Trim("Hurdle edge B",-13,1.41f,4,3,.04f,.65f,orange);

            Group("02 | Slide tunnel");
            Sign("02  SLIDE\nRUN + CTRL  /  HOLD CTRL",-28,3,-17,.2f);
            for (int i=0;i<3;i++)
            {
                float z=-11+i*7;
                // 1.15 m clearance: standing body 1.8 m cannot enter; crouched body 0.95 m can.
                Box("Left support",-30.1f,1.35f,z,.4f,2.7f,3,dark);
                Box("Right support",-25.9f,1.35f,z,.4f,2.7f,3,dark);
                Box("Low clearance roof",-28,1.87f,z,4.4f,1.44f,3,dark);
                Trim("Roof warning",-28,1.34f,z-1.52f,4.4f,.2f,.04f,orange);
                Trim("Lane stripe",-28,.025f,z-3,3.8f,.035f,.2f,cyan);
            }
            Sign("1.15 m CLEARANCE",-28,3.3f,-11,.14f);

            Group("03 | Jump and mantle towers");
            Sign("03  JUMP + MANTLE\nSPACE x2  /  HOLD W AT LEDGE",0,3,-13,.2f);
            Tower(-3,-8,1.3f,3,3);
            Tower(2,-3,2.6f,3.2f,3.2f);
            Tower(-3,2,3.8f,3.2f,3.2f);
            Tower(2,7,5.1f,3.2f,3.2f);
            Sign("1.3 m",-3,1.7f,-8,.14f);
            Sign("2.6 m",2,3,-3,.14f);
            Sign("3.8 m",-3,4.2f,2,.14f);
            Sign("5.1 m",2,5.5f,7,.14f);
            // Separate practice edge with low ceiling: cannot stand/mantle through it.
            Box("Blocked ledge",7,1.1f,-8,2,2.2f,2,dark);
            Box("Low ceiling",7,3.05f,-8,2.6f,.4f,2.6f,red);
            Sign("BLOCKED LEDGE",7,3.7f,-8,.11f);

            Group("04 | Wall run and wall jump");
            Sign("04  WALL RUN\nJUMP NEAR A WALL + W",20,3,-17,.2f);
            // Clear gap 3.6 m: approach either wall before jumping.
            Box("West wall",17.6f,3,-3,1.2f,6,22,blue);
            Box("East wall",22.4f,3,-3,1.2f,6,22,blue);
            for(int i=0;i<6;i++)
            {
                float z=-13+i*4;
                Trim("West run marker",18.22f,2.5f,z,.04f,.13f,3,cyan);
                Trim("East run marker",21.78f,2.5f,z,.04f,.13f,3,cyan);
            }
            Tower(20,11,2.4f,3.4f,3);
            Sign("WALL JUMP / EXIT",20,3.0f,11,.15f);
            // Secondary tall columns to practice alternating wall jumps.
            for(int i=0;i<4;i++) Box("Wall jump column "+i,32+(i%2==0?-2:2),3.5f,-7+i*4,2,7,2.2f,blue);
            Sign("ALTERNATE WALL JUMPS",32,3,-12,.14f);

            Group("05 | Elevated gap course");
            Sign("05  GAP COURSE\nCLIMB / JUMP / DASH",0,3,13,.22f);
            Tower(-7,15,1.2f,4,4);
            Tower(-7,20,2.4f,4,4);
            Tower(-7,26,3.6f,4,4);
            // 6m clear horizontal gap, challenge is double jump plus dash; fall onto lower floor safely.
            Tower(3,26,3.6f,4,4);
            Tower(14,26,4.4f,4,4);
            Sign("6 m GAP",-2,4.2f,26,.17f);
            Sign("7 m GAP",8.5f,4.6f,26,.17f);
            Trim("Gap warning",-4.95f,3.63f,26,.1f,.04f,4,orange);
            Trim("Gap warning",.95f,3.63f,26,.1f,.04f,4,orange);
            Sign("LANDING / T RESET",14,5,26,.14f);

            Group("06 | Shooting while moving");
            Sign("06  COMBAT TARGETS\nLMB / R",-28,3,16,.18f);
            for (int i=0;i<3;i++)
            {
                var target = Box("Target "+(i+1),-33+i*5,1.1f,27,1.2f,2.2f,.5f,red);
                target.AddComponent<TargetDummy>();
                Box("Cover "+i,-33+i*5,.7f,22,2.4f,1.4f,.65f,dark);
            }

            Group("07 | Lighting");
            var sun = new GameObject("Directional light"); sun.transform.SetParent(group);
            var light = sun.AddComponent<Light>(); light.type=LightType.Directional;
            light.intensity=1.15f; sun.transform.rotation=Quaternion.Euler(52,-32,0);
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.56f,.59f,.65f);
            RenderSettings.fog=false;
        }

        static void Group(string name) { group=new GameObject(name).transform; }
        static GameObject Box(string name,float x,float y,float z,float w,float h,float d,Material mat)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name=name; obj.transform.SetParent(group,false);
            obj.transform.localPosition=new Vector3(x,y,z);
            obj.transform.localScale=new Vector3(w,h,d);
            obj.GetComponent<MeshRenderer>().sharedMaterial=mat;
            return obj;
        }
        static void Trim(string name,float x,float y,float z,float w,float h,float d,Material mat)
        {
            var obj=Box(name,x,y,z,w,h,d,mat);
            Object.DestroyImmediate(obj.GetComponent<Collider>());
        }
        static void Tower(float x,float z,float h,float w,float d)
        {
            Box("Climbable tower "+h,x,h*.5f,z,w,h,d,dark);
            Trim("Ledge marking",x,h+.012f,z,w,.024f,d,cyan);
            Trim("Front warning",x,h-.15f,z-d*.5f-.012f,w,.18f,.024f,orange);
        }
        static void Sign(string value,float x,float y,float z,float size)
        {
            var go=new GameObject(value.Split('\n')[0]); go.transform.SetParent(group,false);
            go.transform.localPosition=new Vector3(x,y,z);
            var text=go.AddComponent<TextMesh>();
            text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.GetComponent<MeshRenderer>().sharedMaterial=text.font.material;
            text.text=value; text.anchor=TextAnchor.MiddleCenter; text.alignment=TextAlignment.Center;
            text.fontSize=80; text.characterSize=size; text.color=Color.white;
        }
        static Material Mat(string name,Color color,bool emission=false)
        {
            string path=Materials+name+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(mat!=null) return mat;
            Shader shader=Shader.Find("Standard");
            if(shader==null) shader=Shader.Find("Unlit/Color");
            if(shader==null) throw new System.InvalidOperationException("No compatible shader");
            mat=new Material(shader); mat.color=color;
            if(emission && mat.HasProperty("_EmissionColor"))
            { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor",color*.65f); }
            AssetDatabase.CreateAsset(mat,path);
            return mat;
        }
    }
}
