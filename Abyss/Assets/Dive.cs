using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

public enum Mode { Title, Play, Pause, Pick, Lost, Clear }
public class Dive {
 public const float Dt=1f/240;
 public List<Piece> parts;
 public Mode state;
 public V pos,vel;
 public bool ready=true;
 public int hp=130,shield,attack=10,save,kills,life=80,drains,resets,hits;
 public int doubleChance=15,allChance=5,picks,guardGain=12,healGain=5,armor,shock,links;
 public float guardDelay=12;
 public string[] rewards={"STRIKE   +5","HULL +35   SHIELD +20","OUTLANE SAVES   +3","GUARD YIELD   +5","LEFT HEAL   +5","ARMOR   +2","GUARD COOLDOWN   -1s","PEARL ARC   +4 DAMAGE","THREE PEARLS   +20 HIT"};
 public int[] cards=new int[5];
 public int[] levels=new int[9];
 Random rng;
 int pearls;
 public int Stage=>Math.Min(5,kills/5+1);
 public int Encounter=>Math.Min(5,kills-5*(Stage-1)+1);
 public int MaxLife=>80+18*Math.Min(24,kills)+12*(Math.Min(24,kills)%5);
 public int Damage=>10+2*(Stage-1)+3*(Encounter-1);
 public float clock=10,cool,time;
 public Action<V,string,int> effect;
 V origin,anchor,home;
 float stationary,air,immune;
 Piece enemy;
 Dictionary<Piece,V> arms=new Dictionary<Piece,V>();
 public Dive(List<Piece> layout,int? seed=null){
  rng=seed.HasValue?new Random(seed.Value):new Random();
  parts=layout;
  foreach(var p in parts){
   if(p.type==Kind.Launch)pos=origin=p.a;
   if(p.type==Kind.Enemy){enemy=p;home=p.a;}
   if(p.type==Kind.Left||p.type==Kind.Right)arms[p]=p.b-p.a;
  }
 }
 public void Fire(float power=1){
  if(state!=Mode.Play||!ready)return;
  ready=false;power=Math.Clamp(power,0,1);vel=new V(-8-10*power,-820-320*power);air=stationary=0;anchor=pos;
  effect?.Invoke(pos,"DIVE",440);
 }
 public void Push(){
  if(state!=Mode.Play||ready||cool>0)return;
  vel+=new V(pos.X<210?155:-155,-285);cool=2;
  effect?.Invoke(pos,"PULSE",300);
 }
 void Offer(){
  var pool=new List<int>();
  for(int i=0;i<rewards.Length;i++)
   if((i!=6||guardDelay>2)&&(i!=5||armor<10))pool.Add(i);
  for(int i=0;i<5;i++){
   int j=rng.Next(pool.Count);cards[i]=pool[j];pool.RemoveAt(j);
  }
  int roll=rng.Next(100);
  picks=roll<allChance?5:roll<allChance+doubleChance?2:1;
  state=Mode.Pick;
 }
 void Apply(int id){
  levels[id]++;
  switch(id){
   case 0:attack+=5;break;
   case 1:hp=Math.Min(130,hp+35);shield=Math.Min(50,shield+20);break;
   case 2:save+=3;break;
   case 3:guardGain+=5;break;
   case 4:healGain+=5;break;
   case 5:armor+=2;break;
   case 6:guardDelay--;break;
   case 7:shock+=4;break;
   case 8:links+=20;break;
  }
 }
 public void Choose(int i){
  if(state!=Mode.Pick||i<0||i>=5||cards[i]<0)return;
  if(picks==5){foreach(int id in cards)Apply(id);picks=0;}
  else {Apply(cards[i]);cards[i]=-1;picks--;}
  if(picks==0)state=Mode.Play;
 }
 void Hit(int amount){
  life-=amount;hits++;enemy.flash=.22f;
  effect?.Invoke(enemy.a,"-"+amount,520);
  if(life>0)return;
  kills++;effect?.Invoke(enemy.a,"DEFEATED",740);Return();clock=10;pearls=0;immune=0;
  if(kills==25){state=Mode.Clear;life=0;}
  else {life=MaxLife;Offer();}
 }
 void Hurt(int n,string why){
  int block=Math.Min(shield,n);shield-=block;hp=Math.Max(0,hp-n+block);
  effect?.Invoke(new V(Reef.Center,430),why+(block==n?" / BLOCK": " -"+(n-block)+" HP"),105);
  if(hp==0)state=Mode.Lost;
 }
 void Return(){
  ready=true;pos=origin;vel=V.Zero;air=stationary=0;anchor=origin;
 }
 public void Step(bool left,bool right){
  if(state!=Mode.Play)return;
  time+=Dt;cool=Math.Max(0,cool-Dt);immune=Math.Max(0,immune-Dt);
  float previous=clock;
  if((clock-=Dt)<=0){Hurt(Math.Max(1,Damage-armor),"BITE");clock=10;if(state!=Mode.Play)return;}
  if(previous>2&&clock<=2)effect?.Invoke(enemy.a,"INCOMING",225);
  enemy.a=enemy.b=home+new V(48*(float)Math.Sin(time*(1.32+.12*(Stage-1))),4*(kills%5)*(float)Math.Sin(time*2));
  if(!ready){vel.Y+=930*Dt;pos+=vel*Dt;}
  foreach(var p in parts){
   p.flash=Math.Max(0,p.flash-Dt);
   V old=p.b;
   bool arm=arms.TryGetValue(p,out V rest);
   if(arm){
    bool up=p.type==Kind.Left?left:right;
    float y=p.b.Y-p.a.Y;
    y+=Math.Clamp((up?-42:rest.Y)-y,-1130*Dt,610*Dt);
    p.b=p.a+new V(Math.Sign(rest.X)*(float)Math.Sqrt(Math.Max(0,rest.LengthSquared()-y*y)),y);
   }
   if(ready||p.type==Kind.Launch)continue;
   V d=p.b-p.a;
   float t=Math.Clamp(V.Dot(pos-p.a,d)/Math.Max(.001f,d.LengthSquared()),0,1);
   V offset=pos-p.a-d*t;
   float dist=offset.Length(),limit=p.radius+Reef.BallRadius;
   if(dist>=limit)continue;
   if(p.type==Kind.Heal||p.type==Kind.Guard){
    if(p.flash<=0){
     bool heal=p.type==Kind.Heal;
     if(heal)hp=Math.Min(130,hp+healGain);else shield=Math.Min(50,shield+guardGain);
     effect?.Invoke(pos,heal?"HEAL +"+healGain:"GUARD +"+guardGain,880);p.flash=heal?6:guardDelay;
    }
    continue;
   }
   V n=dist<.001f?new V(0,-1):offset/dist;
   pos+=n*(limit-dist+.01f);
   float impact=V.Dot(vel-(p.b-old)*t/Dt,n);
   if(impact>=0)continue;
   vel-=n*impact*(arm?1.52f:1.78f);
   if(arm&&p.b.Y<old.Y&&n.Y<0){
    float side=p.type==Kind.Left?1:-1;
    vel=new V(side*(460-720*t),-930-180*t);
   }
   if(p.type==Kind.Pearl&&p.flash<=0){
    vel+=n*320;p.flash=.18f;effect?.Invoke(pos,"PING",660);
    pearls++;
    int arc=shock+(pearls%3==0?links:0);
    if(arc>0){Hit(arc);if(state!=Mode.Play)return;}
   }
   if(p.type==Kind.Enemy&&immune<=0){
    immune=.24f;vel+=n*155;
    Hit(attack);if(state!=Mode.Play)return;
   }
   if(vel.LengthSquared()>1440000)vel=V.Normalize(vel)*1200;
  }
  if(ready)return;
  if(pos.Y>Reef.DrainY){
   drains++;
   if(save>0&&Math.Abs(pos.X-Reef.Center)>Reef.OutlaneOffset){save--;effect?.Invoke(pos,"SAVED",780);}
   else Hurt(13,"DRAIN");
   Return();return;
  }
  air+=Dt;stationary+=Dt;
  if(V.DistanceSquared(anchor,pos)>900){stationary=0;anchor=pos;}
  if(stationary>2||air>55||pos.X<0||pos.X>Reef.Width||pos.Y<0){
   resets++;var at=pos;Return();effect?.Invoke(at,"RECALL",370);
  }
 }
}

