using UnityEngine;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

public class Sonar:MonoBehaviour {
 [Range(0,100)] public int doubleChance=15,allChance=5;
 int selected;
 Mode previousMode;
 float hullDisplay,shieldDisplay,enemyDisplay;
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
  signals.Clear();trail.Clear();charging=false;carry=0;selected=0;
  hullDisplay=g.hp;shieldDisplay=g.shield;enemyDisplay=g.life;previousMode=g.state;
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
  if(x<0||x>=1100||y<0||y>=700)return;
  bool Inside(float a,float b,float w,float h)=>x>=a&&x<a+w&&y>=b&&y<b+h;
  if(g.state==Mode.Pick){
   if(down)for(int i=0;i<5;i++)if(Inside(320,238+i*70,460,66)){g.Choose(i);break;}
   return;
  }
  if(g.state!=Mode.Play){
   if(down&&Inside(320,404,460,66))StartOrResume();
   return;
  }
  if(Inside(825,35,240,66)){if(down)g.state=Mode.Pause;}
  else if(Inside(825,426,240,66)){if(down)g.Fire();}
  else if(Inside(35,426,240,66)){if(down)g.Push();}
  else if(Inside(35,550,240,66)||(x>=340&&x<550&&y>=10&&y<690))l=true;
  else if(Inside(825,550,240,66)||(x>=550&&x<760&&y>=10&&y<690))r=true;
 }
 void StartOrResume(){
  if(g.state==Mode.Lost||g.state==Mode.Clear)ResetDive();
  g.state=Mode.Play;
 }
 void Update(){
  scale=Mathf.Min(Screen.width/1100f,Screen.height/700f);
  ox=(Screen.width-1100*scale)/2;oy=(Screen.height-700*scale)/2;
  signals.RemoveAll(a=>Time.time-a.born>1);
  if(previousMode!=g.state){
   charging=false;carry=0;
   if(g.state==Mode.Pick){selected=0;enemyDisplay=g.life;}
   previousMode=g.state;
  }
  float smoothing=1-Mathf.Exp(-12*Time.unscaledDeltaTime);
  hullDisplay=Mathf.Lerp(hullDisplay,g.hp,smoothing);
  shieldDisplay=Mathf.Lerp(shieldDisplay,g.shield,smoothing);
  enemyDisplay=Mathf.Lerp(enemyDisplay,g.life,smoothing);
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
   if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow))MoveChoice(-1);
   if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow))MoveChoice(1);
   if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S)){g.Choose(selected);if(g.state==Mode.Pick&&g.cards[selected]<0)MoveChoice(1);}
   for(int i=0;i<5;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))){g.Choose(i);if(g.state==Mode.Pick&&g.cards[selected]<0)MoveChoice(1);break;}
   return;
  }
  if(g.state!=Mode.Play){charging=false;carry=0;if(Input.GetKeyDown(KeyCode.Return))StartOrResume();return;}
  if(Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.UpArrow))g.Push();
  if(g.ready&&(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.DownArrow))){charging=true;power=0;}
  if(charging){
   power=Mathf.Min(1,power+Time.deltaTime*1.5f);
   if(!Input.GetKey(KeyCode.Space)&&!Input.GetKey(KeyCode.DownArrow)){g.Fire(power);charging=false;}
  }
  carry+=Mathf.Min(Time.deltaTime,.1f);
  while(carry>=Dive.Dt&&g.state==Mode.Play){g.Step(l,r);carry-=Dive.Dt;}
  if(g.state!=Mode.Play)carry=0;
  if(g.ready)trail.Clear();else{trail.Enqueue(g.pos);if(trail.Count>10)trail.Dequeue();}
 }
 void MoveChoice(int direction){
  for(int i=0;i<5;i++){selected=(selected+direction+5)%5;if(g.cards[selected]>=0)return;}
 }
 static Color Hue(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
 void Box(float x,float y,float w,float h,string col){
  GUI.color=Hue(col);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
 }
 void Dot(float x,float y,float radius,string col){
  GUI.color=Hue(col);GUI.DrawTexture(new Rect(x-radius,y-radius,2*radius,2*radius),circle);
 }
 void Rounded(float x,float y,float w,float h,float r,string col){
  Box(x+r,y,w-2*r,h,col);Box(x,y+r,w,h-2*r,col);
  Dot(x+r,y+r,r,col);Dot(x+w-r,y+r,r,col);Dot(x+r,y+h-r,r,col);Dot(x+w-r,y+h-r,r,col);
 }
 void Line(V a,V b,float radius,string col){
  var m=GUI.matrix;
  GUI.matrix=m*Matrix4x4.TRS(new Vector3(a.X,a.Y,0),Quaternion.Euler(0,0,Mathf.Atan2(b.Y-a.Y,b.X-a.X)*Mathf.Rad2Deg),Vector3.one);
  Box(0,-radius,(b-a).Length(),radius*2,col);GUI.matrix=m;
  Dot(a.X,a.Y,radius,col);Dot(b.X,b.Y,radius,col);
 }
 void Text(float x,float y,float w,string s,int size,string col){
  GUI.color=Color.white;style.normal.textColor=Hue(col);style.fontSize=size;
  GUI.Label(new Rect(x,y-25,w,50),s,style);
 }
 void Button(int x,int y,int w,string s,string color){
  Rounded(x,y,w,66,8,color);Rounded(x+2,y+2,w-4,62,6,panel);Box(x+12,y+6,w-24,2,"315367");Text(x,y+33,w,s,19,color);
 }
 void Meter(int x,int y,string title,int value,int max,string color,float display){
  Text(x,y,240,title+"    "+value+" / "+max,19,ice);
  Box(x,y+22,240,8,panel);Box(x,y+22,240f*Mathf.Clamp01(display/Mathf.Max(1,max)),8,color);
 }
 void Board(){
  // Cabinet has a constant-width rim; functional rails below use the very same endpoints as physics.
  Rounded(0,0,420,680,22,"07111D");Rounded(4,4,412,672,19,"275368");
  Rounded(7,7,406,666,17,"122D3D");Rounded(10,10,400,660,14,ink);
  for(int i=6;i>0;i--){
   Dot(210,276,30*i,"123449");Dot(210,276,30*i-1,ink);
  }
  for(int i=0;i<54;i++)Dot(27+i*127%366,58+(i*73+620-g.time*9%620)%510,i%3*.35f+.5f,"235068");
  for(int y=350;y<=600;y+=25)Box(115,y,190,1,"102F40");
  foreach(var p in g.parts){
   if(p.type!=Kind.Heal&&p.type!=Kind.Guard)continue;
   bool heal=p.type==Kind.Heal;float x=p.a.X;
   Rounded(x-16,p.a.Y-48,32,96,12,heal?"103D35":"13364D");
   Box(x-12,p.a.Y-40,24,2,heal?mint:blue);
   for(int j=0;j<3;j++)Text(x-16,p.a.Y+24+j*13,32,"^",15,heal?mint:blue);
  }
  // Clearly distinguish the centre drain from protected outlanes.
  Rounded(28,620,75,36,7,g.save>0?"194638":"291D30");
  Rounded(317,620,75,36,7,g.save>0?"194638":"291D30");
  Text(28,638,75,g.save>0?"SAVE":"OUT",13,g.save>0?mint:red);
  Text(317,638,75,g.save>0?"SAVE":"OUT",13,g.save>0?mint:red);
  Rounded(122,642,176,20,7,"55263A");Text(122,652,176,"DRAIN  /  -13 HP",12,ice);
  foreach(var p in g.parts){
   float x=p.a.X,y=p.a.Y,z=p.radius;
   switch(p.type){
    case Kind.Rail:
     Line(p.a,p.b,z+3,"06121E");Line(p.a,p.b,z,"28576C");Line(p.a,p.b,1.6f,"8FC7D3");break;
    case Kind.Left:case Kind.Right:
     Line(p.a,p.b,z+3,"061520");Line(p.a,p.b,z+1,ice);Line(p.a,p.b,z,p.type==Kind.Left?mint:blue);Line(p.a,p.b,2,"D5FAF6");Dot(x,y,7,"102A3C");Dot(x,y,3,ice);break;
    case Kind.Pearl:
     Dot(x,y,z+6,"091823");Dot(x,y,z+3,"597F86");Dot(x,y,z,p.flash>0?ice:gold);Dot(x,y,z-4,"9B784E");Dot(x,y,z-9,"FFE1A0");Dot(x-5,y-6,4,ice);break;
    case Kind.Heal:case Kind.Guard:
     Dot(x,y,z+3,"061520");Dot(x,y,z,p.flash>0?dim:p.type==Kind.Heal?mint:blue);
     Text(x-20,y,40,p.type==Kind.Heal?"+":"S",17,ink);break;
    case Kind.Enemy:
     float warning=g.clock<2?2+4*Mathf.PingPong(g.time*8,1):0;
     if(warning>0){Dot(x,y,z+warning+6,"8F3545");Dot(x,y,z+warning+2,ink);}
     for(int i=-1-g.kills%5/2;i<=1+g.kills%5/2;i++){
      V a=new V(x+i*10,y+17);
      Line(a,a+new V(8*Mathf.Sin(g.time*4+i),23+6*Mathf.Cos(g.time*4+i)),4,"BE4871");
     }
     Dot(x,y,z,p.flash>0?ice:new[]{red,"F68652","C566FC","FC537B","FFD176"}[Mathf.Min(4,g.Stage-1)]);Dot(x,y-3,z*.79f,"942F57");
     Dot(x,y,16,ink);Dot(x,y,10,gold);Dot(x+3,y,6,ink);Dot(x-4,y-4,3,ice);
     Box(x-42,y-49,84,5,panel);Box(x-42,y-49,84f*Mathf.Clamp01((float)g.life/g.MaxLife),5,red);break;
    case Kind.Launch:
     if(g.ready){Rounded(x-15,y-4,30,43,8,"203746");Box(x-7,y+15,14,19,"B89A65");Text(x-20,y-31,40,"^",25,gold);}
     break;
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
  Rounded(12,10,308,680,16,"1D3D4F");Rounded(14,12,304,676,14,ink);
  Rounded(780,10,308,680,16,"1D3D4F");Rounded(782,12,304,676,14,ink);
  Text(0,70,310,"A B Y S S",38,mint);Text(0,110,310,"PINBALL SURVIVOR",17,dim);
  Meter(35,170,"HULL",g.hp,130,mint,hullDisplay);Meter(35,235,"SHIELD",g.shield,50,blue,shieldDisplay);
  Text(0,316,310,"STRIKE   "+g.attack+"     SAVE   "+g.save,19,gold);
  Text(0,365,310,"LEFT CHANNEL   +"+g.healGain+" HP",16,mint);
  Button(35,426,240,g.cool>0?"PULSE   "+g.cool.ToString("0.0"):"W   /   NUDGE",mint);
  Button(35,550,240,"A    <    LEFT",l?ice:mint);
  Button(825,35,240,"P   /   PAUSE",dim);
  Text(790,153,310,"DEPTH  0"+Mathf.Min(5,g.Stage)+"    /    "+g.Encounter+" OF 5",21,gold);
  Meter(825,216,new[]{"FRY","POLYP","MANTA","SQUID","QUEEN"}[g.Encounter-1],g.life,g.MaxLife,red,enemyDisplay);
  Text(790,283,310,"BITE  -"+Mathf.Max(1,g.Damage-g.armor)+"  IN  "+Mathf.Max(0,g.clock).ToString("0.0")+"s",21,g.clock<2?gold:red);
  Box(825,308,240,7,panel);Box(825,308,240*Mathf.Clamp01(g.clock/10),7,g.clock<2?gold:red);
  Text(790,365,310,"RIGHT CHANNEL   +"+g.guardGain+" S",16,blue);
  Button(825,426,240,g.ready?"SPACE   /   FIRE":"IN PLAY",gold);
  if(charging)Box(825,500,240*power,6,gold);
  Button(825,550,240,"RIGHT    >    D",r?ice:blue);
  Text(0,665,310,"ARMOR "+g.armor+"   ARC "+g.shock+"   LINK "+g.links,15,dim);
  Text(790,665,310,"GUARD COOLDOWN   "+g.guardDelay+"s",15,dim);
  var ui=GUI.matrix;
  GUI.matrix=ui*Matrix4x4.Translate(new Vector3(340,10,0));Board();GUI.matrix=ui;
  if(g.state!=Mode.Play){
   Rounded(276,128,548,490,14,mint);Rounded(278,130,544,486,12,ink);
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
    Text(280,284,540,g.state==Mode.Title?"25 ENEMIES  /  FIVE DEPTHS":"DEFEATED    "+g.kills+"     HITS    "+g.hits,21,ice);
    Text(280,340,540,"Strike the enemy. Use left HEAL and right GUARD.",18,dim);
    Button(320,404,460,g.state==Mode.Pause?"RESUME":g.state==Mode.Title?"START DIVE":"RETRY",gold);
    Text(280,522,540,"A / D   FLIP      SPACE   FIRE      W   NUDGE",17,dim);
   }
  }
  GUI.matrix=prior;GUI.color=Color.white;
 }
}

