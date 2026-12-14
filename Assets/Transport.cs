using System.Collections;
using UnityEngine;
using Game.Core;
using static Game.Presentation.Field;

namespace Game.Presentation
{
    public partial class Commander
    {
        // Only presentation objects live in these arrays. The saved position remains
        // the carrier's board cell. Slot assignment never depends on boarding order.
        readonly Transform[] decks = new Transform[39];
        readonly bool[] aboard = new bool[39];
        static bool Transport(Kind k) => k==Kind.Tank || k==Kind.Plane || k==Kind.Navy || k==Kind.Base || k==Kind.Engineer;
        static float TokenSize(Kind k) => k==Kind.Plane || k==Kind.Navy ? .94f : .83f;
        static float PassengerScale(Kind host,Kind sub)
        {
            if(host==Kind.Base) return .42f;
            if(host==Kind.Engineer) return .49f;
            if(host==Kind.Tank) return .59f;
            if(host==Kind.Plane) return Person(sub) ? .43f : .46f;
            return sub==Kind.Plane ? .44f : Person(sub) ? .49f : .41f;
        }
        static Vector3 Place(Kind host,Kind sub)
        {
            if(host==Kind.Base) return new Vector3(0,.085f,.424f);
            if(host==Kind.Engineer) return new Vector3(.335f,.144f,0);
            if(host==Kind.Tank) return new Vector3(.335f,.159f,-.249f);
            if(host==Kind.Plane) return Person(sub) ? new Vector3(.163f,.036f,.06f) : new Vector3(-.114f,.036f,0);
            return new Vector3(sub==Kind.Plane ? -.266f : .254f,.177f,-.088f);
        }
        static Quaternion Facing(Kind host,Kind sub) =>
            Quaternion.Euler(0,Person(sub) ? 90 : 0,0);

        // A saddle and steps, a suspended open gondola or a pair of outrigger
        // decks. Coordinates are in units of the longest edge of the host.
        Transform Deck(int host)
        {
            if(decks[host]) return decks[host];
            var engine=engines[host];
            var d=decks[host]=new GameObject("Transport").transform;
            d.SetParent(engine.body,false);
            d.localScale=Vector3.one*engine.size;
            const string steel="33444b",rim="819593",paint="ddad50",rubber="1a252b",red="c54b32";
            void Box(float x,float y,float z,float w,float h,float l,string color,float tilt=0)
            {
                var part=field.Part(d,PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(w,h,l),color);
                part.transform.localRotation=Quaternion.Euler(0,tilt,0);
            }
            void Bench(float x,float y,float z,float w)
            {
                Box(x,y-.019f,z,w,.038f,w*1.41f,steel);
                Box(x,y+.005f,z,w,.017f,w*1.31f,"977653");
                Box(x-w*.51f,y+.038f,z,.018f,.131f,w*1.36f,steel);
                Box(x-w*.51f,y+.112f,z,.022f,.017f,w*1.38f,paint);
            }
            if(engine.kind==Kind.Engineer)
            {
                // Folding pontoon with transverse planks and brass edge cleats.
                for(int q=-1;q<=1;q+=2)
                {
                    Box(.335f+q*.185f,.056f,0,.103f,.109f,.69f,"425956");
                    Box(.335f+q*.185f,.056f,.331f,.116f,.113f,.031f,paint);
                    Box(.335f+q*.185f,.056f,-.331f,.116f,.113f,.031f,paint);
                }
                for(int j=0;j<9;j++) Box(.335f,.121f,(j-4)*.067f,.48f,.043f,.059f,j%2==0?"93603a":"c38d52");
                Box(.097f,.19f,-.015f,.035f,.052f,.451f,steel);
                Box(.097f,.26f,-.205f,.026f,.18f,.023f,rim);
                Box(.097f,.26f,.205f,.026f,.18f,.023f,rim);
                Box(.097f,.359f,0,.03f,.039f,.441f,paint);
            }
            else if(engine.kind==Kind.Base)
            {
                Box(0,.042f,.387f,.428f,.08f,.21f,steel);
                foreach(int q in new[]{-1,1}) Box(q*.176f,.299f,.422f,.034f,.51f,.045f,rim);
                Box(0,.553f,.422f,.414f,.049f,.094f,paint);
                Box(-.183f,.654f,.407f,.019f,.511f,.019f,paint);
                Box(-.061f,.836f,.407f,.224f,.122f,.016f,red);
                Box(-.062f,.836f,.407f,.059f,.059f,.022f,paint,45);
                foreach(int q in new[]{-1,1})
                {
                    Box(q*.079f,.308f,.453f,.141f,.426f,.023f,"4c6268");
                    d.GetChild(d.childCount-1).name=q<0 ? "West" : "East";
                }
            }
            else if(engine.kind==Kind.Tank)
            {
                Bench(.31f,.287f,-.249f,.152f);
                foreach(int q in new[]{-1,1})
                {
                    Box(.309f,.194f,-.249f+q*.092f,.063f,.149f,.021f,steel);
                    Box(.372f,.236f,-.249f+q*.092f,.019f,.103f,.019f,rim);
                }
                Box(.408f,.144f,-.249f,.169f,.029f,.226f,steel);
                Box(.486f,.154f,-.249f,.014f,.019f,.226f,paint);
                Box(.375f,.084f,-.249f,.064f,.019f,.181f,rim);
                for(int j=0;j<5;j++)
                    Box(.403f,.161f,-.329f+.04f*j,.128f,.005f,.012f,rubber);
                foreach(int q in new[]{-1,1})
                {
                    Box(.31f,.256f,-.249f+.103f*q,.142f,.018f,.014f,"64766a");
                    Box(.346f,.202f,-.249f+.096f*q,.038f,.064f,.017f,rubber);
                    Box(.346f,.226f,-.249f+.096f*q,.041f,.012f,.022f,red);
                }
            }
            else if(engine.kind==Kind.Plane)
            {
                engine.body.GetChild(0).localPosition+=Vector3.up*(.475f*engine.size);
                Box(0,.017f,0,.61f,.038f,.534f,steel);
                Bench(.147f,.124f,.06f,.122f);
                for(int q=-1;q<=1;q+=2)
                {
                    Box(q*.294f,.018f,0,.029f,.038f,.542f,rubber);
                    Box(q*.293f,.043f,0,.026f,.026f,.539f,paint);
                    Box(q*.16f,.516f,-.056f,.133f,.095f,.47f,"526364");
                    for(int j=0;j<6;j++)
                    {
                        Box(q*.31f,.021f,-.21f+.082f*j,.006f,.021f,.038f,j==0?red:rim);
                        Box(q*.229f,.503f,-.199f+.051f*j,.007f,.042f,.023f,rubber);
                    }
                    for(int k=-1;k<=1;k+=2)
                    {
                        Box(q*.284f,.283f,k*.238f,.021f,.498f,.03f,rim);
                        Box(q*.284f,.342f,k*.238f,.026f,.073f,.035f,red);
                        Box(q*.284f,.302f,k*.238f,.026f,.012f,.035f,paint);
                        Box(q*.284f,.069f,k*.238f,.044f,.064f,.047f,rim);
                        Box(q*.18f,.527f,k*.238f,.247f,.041f,.039f,steel);
                    }
                }
            }
            else
            {
                foreach(int q in new[]{-1,1})
                {
                    Box(q*.247f,.155f,-.091f,.319f,.043f,.606f,"4e626b");
                    Box(q*.287f,.10f,-.091f,.185f,.087f,.495f,steel);
                    Box(q*.287f,.063f,-.091f,.162f,.038f,.457f,red);
                    Box(q*.408f,.148f,-.091f,.011f,.024f,.603f,rubber);
                    for(int j=0;j<7;j++)
                    {
                        Box(q*.412f,.149f,.148f-j*.079f,.012f,.018f,.049f,j%3==0?red:rim);
                        Box(q*.252f,.1772f,.12f-j*.079f,.267f,.002f,.004f,steel);
                    }
                    foreach(int sign in new[]{-1,1})
                    {
                        Box(q*.25f,.182f,-.091f+sign*.28f,.246f,.011f,.015f,paint);
                        Box(q*.377f,.19f,-.091f+sign*.282f,.034f,.028f,.033f,red);
                    }
                    Box(q*.4f,.181f,-.091f,.013f,.012f,.606f,paint);
                    for(int j=0;j<6;j++)
                        Box(q*.365f,.179f,.149f-j*.096f,.012f,.005f,.054f,"e3dec6");
                    for(int j=0;j<3;j++)
                        Box(q*.16f,.119f,.147f-j*.228f,.31f,.046f,.053f,rim);
                }
            }
            return d;
        }
        void Stow(int host,int id,Kind sub)
        {
            var deck=Deck(host);
            var k=engines[host].kind;
            var obj=views[id];
            if(k==Kind.Navy && Person(sub))
            {
                field.Part(deck,PrimitiveType.Cube,new Vector3(.23f,.225f,-.088f),
                    new Vector3(.139f,.097f,.216f),"836547");
            }
            obj.transform.SetParent(deck,false);
            obj.transform.localPosition=Place(k,sub);
            obj.transform.localScale=Vector3.one*PassengerScale(k,sub)/TokenSize(sub);
            obj.transform.localRotation=Facing(k,sub);
            aboard[id]=true;
            if(Person(sub)) Run(obj,k==Kind.Base ? "Idle" : "Ride");
            else obj.GetComponentInChildren<Animation>()?.Stop();
        }
        void UnloadModels()
        {
            for(int id=0;id<decks.Length;id++)
            {
                if(aboard[id]) views[id]=null;
                aboard[id]=false;
                if(decks[id])
                {
                    var engine=engines[id];
                    if(engine.kind==Kind.Plane && engine.body)
                        engine.body.GetChild(0).localPosition-=Vector3.up*(.475f*engine.size);
                    decks[id].gameObject.SetActive(false);
                    Destroy(decks[id].gameObject);
                    decks[id]=null;
                }
            }
        }
        void DrawRiders()
        {
            foreach(var u in S.units)
            {
                if(!u.Alive || Hidden(S,u) || u.carrier==0 || !engines[u.carrier].body ||
                    !Transport(S.units[u.carrier].k)) continue;
                views[u.id]=Piece(u.side==0 ? game.data.red : game.data.blue,u.k,null,TokenSize(u.k),u.id);
                Stow(u.carrier,u.id,u.k);
                Decorate(views[u.id],u.k,TokenSize(u.k),u.hero,u.checking);
            }
        }
        static float Ease(float t,float a,float b) => Mathf.SmoothStep(0,1,(t-a)/(b-a));

        IEnumerator Transfer(int host,int id,Kind sub,Vector3 start,bool leaving,bool demo)
        {
            int token=epoch;
            var k=engines[host].kind;
            var deck=Deck(host);
            var g=views[id];
            var tr=g.transform;
            bool human=Person(sub);
            var end=deck.TransformPoint(Place(k,sub));
            var face=deck.rotation*Facing(k,sub);
            var outwards=k==Kind.Base ? deck.forward : deck.right*(Place(k,sub).x>0 ? 1 : -1);
            float size=engines[host].size;
            float scale=PassengerScale(k,sub)*size/TokenSize(sub);
            if(leaving)
            {
                tr.SetParent(null,true);
                aboard[id]=false;
                var side=start-deck.position;
                start=deck.position+Vector3.ClampMagnitude(side,.68f);
            }
            else
            {
                // Hide the two token rings before scaling down the passenger.
                for(int j=1;j<tr.childCount;j++) tr.GetChild(j).gameObject.SetActive(false);
            }
            var anim=g.GetComponentInChildren<Animation>();
            if(anim) anim.Stop();
            Level(id,0);
            Level(host,0);
            Sound(sub,1);
            var near=k==Kind.Base ? deck.position+deck.forward*.72f*size : deck.position+outwards*size*.665f+deck.forward*Place(k,sub).z*size;
            float duration=demo ? 3.05f : leaving ? .87f : 1.61f;
            float clock=0;
            while(clock<1 && !skip)
            {
                if(epoch!=token) yield break;
                if(pause) { yield return null; continue; }
                clock=Mathf.Min(1,clock+Time.deltaTime*(demo ? 1 : options.speed)/duration);
                float t=leaving ? 1-clock : clock;
                float approach=Ease(t,0,.36f);
                float board=Ease(t,.32f,.96f);
                float foot=Ease(t,.33f,.54f)*.39f+Ease(t,.52f,.8f)*.61f;
                var p=Vector3.Lerp(Vector3.Lerp(start,near,approach),end,board);
                float arch=Mathf.Sin(board*Mathf.PI);
                float rise=human ? foot : board;
                p.y=Mathf.Lerp(start.y,end.y,rise)+size*arch*(human ? .096f : sub==Kind.Plane ? .39f : .08f);
                tr.position=p;
                var first=Quaternion.LookRotation((near-start).sqrMagnitude>.00001f ? near-start : -outwards);
                var walk=Quaternion.Slerp(first,Quaternion.LookRotation(-outwards),Ease(t,.18f,.41f));
                tr.rotation=Quaternion.Slerp(walk,face,Ease(t,.56f,.91f))*
                    Quaternion.Euler(-arch*(human ? 0 : 7),0,sub==Kind.Plane ? arch*13 : 0);
                tr.localScale=Vector3.one*Mathf.Lerp(demo ? scale*1.23f : 1,scale,Ease(t,0,.44f));
                if(human)
                {
                    if(k==Kind.Base) Pose(g,"Travel",(t*2.53f)%1);
                    else if(t<.26f) Pose(g,"Travel",t/.32f);
                    else Pose(g,"Climb",Mathf.Clamp01((t-.32f)/.64f),"Travel",Ease(t,.26f,.39f),(t/.32f)%1);
                }
                if(k==Kind.Base)
                {
                    float door=Ease(t,.12f,.42f)*(1-Ease(t,.76f,1));
                    foreach(var leaf in new[]{"East","West"})
                    {
                        var hinge=deck.Find(leaf);
                        var at=hinge.localPosition;
                        at.x=(leaf=="East"?1:-1)*(.079f+.145f*door);
                        hinge.localPosition=at;
                    }
                    tr.rotation=Quaternion.LookRotation(leaving ? outwards : -outwards);
                }
                if(k==Kind.Engineer)
                {
                    float lift=Ease(t,.06f,.39f);
                    deck.localScale=Vector3.one*(size*Mathf.Lerp(.05f,1,lift));
                    deck.localRotation=Quaternion.Euler(0,0,-15*(1-lift));
                    Pose(views[host] ? views[host] : model,"Signal",t);
                }
                if(demo)
                {
                    float wide=Ease(t,0,.19f)*(1-Ease(t,.2f,.87f));
                    var look=deck.position+Vector3.up*(k==Kind.Plane ? .61f : .47f);
                    field.Aim(look+outwards*(wide*.39f),0,studioPitch+wide*5,studioDistance+wide*2.3f);
                }
                effects.StartFrame(options.quality);
                effects.Boarding(p,deck.forward,k,sub,t,size);
                if(options.fx) effects.Show(); else effects.Hide();
                yield return null;
            }
            effects.Hide();
            if(leaving)
            {
                tr.position=start;
                tr.localScale=Vector3.one;
            }
            else Stow(host,id,sub);
        }
        IEnumerator ExhibitCargo(string choice)
        {
            int token=epoch;
            busy=true;
            pause=skip=false;
            Emit("animate");
            UnloadModels();
            ResetStudio();
            revolving=false;
            spin=galleryKind==Kind.Navy ? 148 : galleryKind==Kind.Plane ? 139 : 124;
            studioPitch=galleryKind==Kind.Plane ? 8 : galleryKind==Kind.Navy ? 36 : 21;
            studioDistance=galleryKind==Kind.Tank ? 3.43f : 4.14f;
            model.transform.rotation=Quaternion.Euler(0,spin,0);
            Kind[] cargo=galleryKind==Kind.Engineer ? new[]{Kind.Artillery} : galleryKind==Kind.Base ? new[]{Kind.Commander} : choice=="lift" ? new[]{Kind.Tank,Kind.Infantry} :
                choice=="wingtank" ? new[]{Kind.Plane,Kind.Tank} :
                choice=="wingtroop" ? new[]{Kind.Plane,Kind.Infantry} :
                new[]{choice=="armor" ? Kind.Tank : choice=="wing" ? Kind.Plane : Kind.Infantry};
            int id=0;
            foreach(var sub in cargo)
            {
                id++;
                views[id]=Piece(galleryNation,sub,null,TokenSize(sub),id);
                var start=model.transform.right*(Place(galleryKind,sub).x>0 ? 1.57f : -1.57f)+model.transform.forward*.39f;
                if(sub==Kind.Plane) start.y=1.02f;
                yield return Transfer(0,id,sub,start,false,true);
                if(epoch!=token) yield break;
            }
            revolving=true;
            busy=false;
            Emit("gallery");
        }
    }
}
