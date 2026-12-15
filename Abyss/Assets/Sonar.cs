using UnityEngine;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

public class Sonar:MonoBehaviour {
 [Range(0,100)] public int doubleChance=15,allChance=5;
 int selected;
 Dive g;
 Texture2D circle;
 GUIStyle style;
 AudioSource sound;
 Dictionary<int,AudioClip> tones=new Dictionary<int,AudioClip>();
 struct Signal { public V at; public string label; public float born; }
 List<Signal> signals=new List<Signal>();
 Queue<V> trail=new Queue<V>();
 const string ink="061524",panel="0D2739",mint="60FFD1",ice="DFFAFF",blue="4CBFFF",red="FF655E",gold="FFD176",dim="70A1B6";
 float scale,ox,oy,carry;
 bool l,r,charging;
 float power;
 void Awake(){
  if(!GetComponent<Camera>()){var cam=gameObject.AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.orthographic=true;cam.orthographicSize=350;}
  if(!GetComponent<AudioListener>())gameObject.AddComponent<AudioListener>();
  Application.targetFrameRate=60;
  Input.simulateMouseWithTouches=false;
  sound=gameObject.AddComponent<AudioSource>();sound.playOnAwake=false;
  circle=new Texture2D(128,128,TextureFormat.RGBA32,true);
  for(int y=0;y<128;y++)for(int x=0;x<128;x++)
   circle.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(63.9f-Vector2.Distance(new Vector2(x,y),new Vector2(63.5f,63.5f)))));
  circle.Apply();ResetDive();
 }
 void ResetDive(){
  var layout=new List<Piece>();
  var items=FindObjectsByType<Fixture>(FindObjectsSortMode.None);
  System.Array.Sort(items,(a,b)=>a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex()));
  foreach(var item in items)layout.Add(item.Read());
  g=new Dive(layout.Count==0?Reef.Layout():layout);g.effect=Ping;g.doubleChance=doubleChance;g.allChance=allChance;
  signals.Clear();trail.Clear();charging=false;carry=0;
 }
 void Ping(V point,string label,int hz){
  signals.Add(new Signal{at=point,label=label,born=Time.time});
  if(!tones.TryGetValue(hz,out AudioClip clip)){
   float[] data=new float[9600];
   for(int i=0;i<data.Length;i++){
    float t=i/48000f;
    data[i]=.21f*Mathf.Sin(6.283f*hz*t*(1-.65f*t))*Mathf.Exp(-24*t);
   }
   clip=AudioClip.Create("Sonar",data.Length,1,48000,false);
   clip.SetData(data,0);tones[hz]=clip;
  }
  sound.PlayOneShot(clip);
 }
 void Pointer(Vector2 at,bool down){
  float x=(at.x-ox)/scale,y=(Screen.height-at.y-oy)/scale;
  if(g.state==Mode.Pick){
   if(down&&x>320&&x<780&&y>=236&&y<586)g.Choose((int)((y-236)/70));
   return;
  }
  if(g.state!=Mode.Play){
   if(down&&x>320&&x<780&&y>390&&y<490)StartOrResume();
   return;
  }
  if(x>800&&y<116){if(down)g.state=Mode.Pause;}
  else if(x>800&&y>390&&y<516){if(down)g.Fire();}
  else if(x<295&&y>390&&y<516){if(down)g.Push();}
  else if(x<550)l=true;else r=true;
 }
 void StartOrResume(){
  if(g.state==Mode.Lost||g.state==Mode.Clear)ResetDive();
  g.state=Mode.Play;
 }
 void Update(){
  scale=Mathf.Min(Screen.width/1100f,Screen.height/700f);
  ox=(Screen.width-1100*scale)/2;oy=(Screen.height-700*scale)/2;
  signals.RemoveAll(a=>Time.time-a.born>1);
  l=Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow);
  r=Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow);
  if(Input.GetMouseButton(0))Pointer(Input.mousePosition,Input.GetMouseButtonDown(0));
  for(int i=0;i<Input.touchCount;i++){
   Touch t=Input.GetTouch(i);
   if(t.phase!=TouchPhase.Ended&&t.phase!=TouchPhase.Canceled)Pointer(t.position,t.phase==TouchPhase.Began);
  }
  if(Input.GetKeyDown(KeyCode.P)) {
   if(g.state==Mode.Play)g.state=Mode.Pause;else if(g.state==Mode.Pause)g.state=Mode.Play;
  }
  if(g.state==Mode.Pick){
   if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow))selected=(selected+4)%5;
   if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow))selected=(selected+1)%5;
   if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))g.Choose(selected);
   for(int i=0;i<5;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))g.Choose(i);
   return;
  }
  if(g.state!=Mode.Play){if(Input.GetKeyDown(KeyCode.Return))StartOrResume();return;}
  if(Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.UpArrow))g.Push();
  if(g.ready&&(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.DownArrow))){charging=true;power=0;}
  if(charging){
   power=Mathf.Min(1,power+Time.deltaTime*1.5f);
   if(!Input.GetKey(KeyCode.Space)&&!Input.GetKey(KeyCode.DownArrow)){g.Fire(power);charging=false;}
  }
  carry+=Mathf.Min(Time.deltaTime,.1f);
  while(carry>=Dive.Dt){g.Step(l,r);carry-=Dive.Dt;}
  if(g.ready)trail.Clear();else{trail.Enqueue(g.pos);if(trail.Count>10)trail.Dequeue();}
 }
 static Color Hue(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
 void Box(float x,float y,float w,float h,string col){
  GUI.color=Hue(col);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
 }
 void Dot(float x,float y,float radius,string col){
  GUI.color=Hue(col);GUI.DrawTexture(new Rect(x-radius,y-radius,2*radius,2*radius),circle);
 }
 void Line(V a,V b,float radius,string col){
  var m=GUI.matrix;
  GUIUtility.RotateAroundPivot(Mathf.Atan2(b.Y-a.Y,b.X-a.X)*Mathf.Rad2Deg,new Vector2(a.X,a.Y));
  Box(a.X,a.Y-radius,(b-a).Length(),radius*2,col);GUI.matrix=m;
  Dot(a.X,a.Y,radius,col);Dot(b.X,b.Y,radius,col);
 }
 void Text(float x,float y,float w,string s,int size,string col){
  GUI.color=Color.white;style.normal.textColor=Hue(col);style.fontSize=size;
  GUI.Label(new Rect(x,y-25,w,50),s,style);
 }
 void Button(int x,int y,int w,string s,string color){
  Box(x,y,w,66,color);Box(x+2,y+2,w-4,62,panel);Text(x,y+33,w,s,21,color);
 }
 void Meter(int x,int y,string title,int value,int max,string color){
  Text(x,y,240,title+"    "+value+" / "+max,19,ice);
  Box(x,y+22,240,8,panel);Box(x,y+22,240f*value/max,8,color);
 }
 void Board(){
  Box(0,0,420,680,ink);
  for(int i=6;i>0;i--){
   Dot(210,276,32*i,"124053");Dot(210,276,32*i-1,ink);
  }
  for(int i=0;i<65;i++)Dot(23+i*127%374,55+(i*73+620-g.time*9%620)%545,i%3*.5f+.6f,"23617A");
  for(int s=-1;s<=1;s+=2){
   int x=210+s*172;
   Box(x-11,132,22,156,s<0?"104637":"133858");
   for(int j=0;j<3;j++)Text(x-16,243+j*16,32,"^",17,s<0?mint:blue);
   Text(x-20,585,40,g.save>0?"S":"!",24,g.save>0?mint:red);
  }
  Box(16,651,388,4,red);Text(80,633,260,"D R A I N    /    -13",16,red);
  foreach(var p in g.parts){
   float x=p.a.X,y=p.a.Y,z=p.radius;
   switch(p.type){
    case Kind.Rail:
     Line(p.a,p.b,z+3,"10374B");Line(p.a,p.b,z,"27708B");Line(p.a,p.b,1.4f,"80D9E8");break;
    case Kind.Left:case Kind.Right:
     Line(p.a,p.b,z+2,ice);Line(p.a,p.b,z,p.type==Kind.Left?mint:blue);Dot(x,y,6,ink);break;
    case Kind.Pearl:
     Dot(x,y,z+5,"144357");Dot(x,y,z,p.flash>0?ice:gold);Dot(x,y,z-4,"703C31");Dot(x,y,z-9,gold);Dot(x-4,y-5,4,ice);break;
    case Kind.Heal:case Kind.Guard:
     Dot(x,y,z,p.flash>0?dim:p.type==Kind.Heal?mint:blue);
     Text(x-20,y,40,p.type==Kind.Heal?"+":"S",17,ink);break;
    case Kind.Enemy:
     for(int i=-1-g.kills%5/2;i<=1+g.kills%5/2;i++){
      V a=new V(x+i*10,y+17);
      Line(a,a+new V(8*Mathf.Sin(g.time*4+i),23+6*Mathf.Cos(g.time*4+i)),4,"BE4871");
     }
     Dot(x,y,z,p.flash>0?ice:new[]{red,"F68652","C566FC","FC537B","FFD176"}[Mathf.Min(4,g.Stage-1)]);Dot(x,y-3,z*.79f,"942F57");
     Dot(x,y,16,ink);Dot(x,y,10,gold);Dot(x+3,y,6,ink);Dot(x-4,y-4,3,ice);
     Box(x-42,y-49,84,5,panel);Box(x-42,y-49,84f*g.life/g.MaxLife,5,red);break;
    case Kind.Launch:if(g.ready)Text(x-20,y-32,40,"^",25,gold);break;
   }
  }
  int index=0;
  foreach(var v in trail)Dot(v.X,v.Y,++index*.8f,"37B9C3");
  Dot(g.pos.X,g.pos.Y,11,blue);Dot(g.pos.X,g.pos.Y,9,ice);Dot(g.pos.X-2,g.pos.Y-3,4,"FFFFFF");
  foreach(var a in signals){
   float t=Time.time-a.born;
   Text(Mathf.Clamp(a.at.X,66,354)-75,a.at.Y-22-50*t,150,a.label,19,gold);
  }
 }
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||scale<=0)return;
  if(style==null)style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
  var prior=GUI.matrix;
  GUI.matrix=Matrix4x4.TRS(new Vector3(ox,oy,0),Quaternion.identity,new Vector3(scale,scale,1));
  Box(0,0,1100,700,"040E1B");
  Text(0,70,310,"A B Y S S",38,mint);Text(0,110,310,"SONAR   /   01",17,dim);
  Meter(35,170,"HULL",g.hp,130,mint);Meter(35,235,"SHIELD",g.shield,50,blue);
  Text(0,316,310,"STRIKE   "+g.attack+"     SAVE   "+g.save,19,gold);
  Text(0,365,310,"LEFT CHANNEL   +"+g.healGain+" HP",16,mint);
  Button(35,426,240,g.cool>0?"PULSE   "+g.cool.ToString("0.0"):"W   /   NUDGE",mint);
  Button(35,550,240,"A    <    LEFT",l?ice:mint);
  Button(825,35,240,"P   /   PAUSE",dim);
  Text(790,153,310,"DEPTH  0"+Mathf.Min(5,g.Stage)+"    /    "+(g.kills%5+1)+" OF 5",21,gold);
  Meter(825,216,new[]{"FRY","POLYP","MANTA","SQUID","QUEEN"}[g.kills%5],g.life,g.MaxLife,red);
  Text(790,298,310,"BITE  -"+Mathf.Max(1,g.Damage-g.armor)+"   IN   "+g.clock.ToString("0.0")+"s",21,red);
  Text(790,365,310,"RIGHT CHANNEL   +"+g.guardGain+" S",16,blue);
  Button(825,426,240,g.ready?"SPACE   /   FIRE":"IN PLAY",gold);
  if(charging)Box(825,500,240*power,6,gold);
  Button(825,550,240,"RIGHT    >    D",r?ice:blue);
  Text(0,665,310,"ARMOR "+g.armor+"   ARC "+g.shock+"   LINK "+g.links,15,dim);
  Text(790,665,310,"GUARD COOLDOWN   "+g.guardDelay+"s",15,dim);
  var ui=GUI.matrix;
  GUI.matrix=ui*Matrix4x4.Translate(new Vector3(340,10,0));Board();GUI.matrix=ui;
  if(g.state!=Mode.Play){
   Box(276,128,548,490,mint);Box(278,130,544,486,ink);
   bool pick=g.state==Mode.Pick;
   string title=g.state==Mode.Title?"A B Y S S":pick?(g.picks==5?"TAKE ALL":g.picks==2?"CHOOSE TWO":"CHOOSE ONE"):g.state==Mode.Lost?"SIGNAL LOST":g.state==Mode.Clear?"SURFACED":"PAUSED";
   Text(280,183,540,title,44,mint);
   if(pick){
    for(int i=0;i<5;i++){
     int id=g.cards[i];
     string label=id<0?"TAKEN":(i+1)+"   /   "+g.rewards[id]+"   LV "+(g.levels[id]+1);
     Button(320,238+i*70,460,label,id<0?dim:i==selected?gold:mint);
    }
   }else{
    Text(280,284,540,g.state==Mode.Title?"PINBALL    /    FIVE DEPTHS":"DEFEATED    "+g.kills+"     HITS    "+g.hits,21,ice);
    Text(280,340,540,"Hit the eye before it bites. Keep your hull intact.",18,dim);
    Button(320,404,460,g.state==Mode.Pause?"RESUME":g.state==Mode.Title?"START DIVE":"RETRY",gold);
    Text(280,522,540,"A / D   FLIP      SPACE   FIRE      W   NUDGE",17,dim);
   }
  }
  GUI.matrix=prior;GUI.color=Color.white;
 }
}
