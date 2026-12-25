using System;
for(int i=0;i<15;i++){
 var g=new Dive(Reef.Layout(),i){state=Mode.Play};
 int shots=0,early=0,last=0;
 for(int j=0;j<240*600&&g.state!=Mode.Lost&&g.state!=Mode.Clear;j++){
  while(g.state==Mode.Pick){int ix=Array.IndexOf(g.cards,g.hp<65?1:0);if(ix<0)ix=Array.FindIndex(g.cards,x=>x>=0);g.Choose(ix);}
  if(g.ready){shots++;last=j;g.Fire(i==12?1:i==13?0:i==14?.25f:.55f+i*.04f);}
  bool swing=i>0&&g.pos.Y>518+(i%12)*5&&g.vel.Y>0;
  g.Step(swing&&g.pos.X<210,swing&&g.pos.X>=210);
  if(g.ready&&g.state==Mode.Play&&j-last<480)early++;
 }
 Console.WriteLine($"{i}: {g.state} K{g.kills} H{g.hits} D{g.drains}/{shots} fast{early} recall{g.resets}");
}
if(args.Length>0)
 foreach(var p in Reef.Layout())Console.WriteLine($"{(int)p.type} {p.type} {p.a.X} {-p.a.Y} {p.b.X-p.a.X} {p.a.Y-p.b.Y} {p.radius}");
foreach(int n in new[]{1,2,5}){
 var g=new Dive(Reef.Layout(),42){state=Mode.Play,life=1,doubleChance=n==2?100:0,allChance=n==5?100:0};
 g.ready=false;g.pos=new System.Numerics.Vector2(210,236);g.vel.Y=200;
 g.Step(false,false);
 if(g.state!=Mode.Pick||g.picks!=n||new System.Collections.Generic.HashSet<int>(g.cards).Count!=5)throw new Exception("offer");
 g.Choose(0);
 if(n==2){g.Choose(0);if(g.picks!=1)throw new Exception("duplicate");g.Choose(1);}
 if(g.state!=Mode.Play||System.Linq.Enumerable.Sum(g.levels)!=n)throw new Exception("reward");
 Console.WriteLine($"Reward {n} OK");
}


// Regression checks for the rebuilt cabinet and its collision/scene design.
var table=Reef.Layout();
if(table.Count!=33)throw new Exception("fixture count");
for(int i=0;i<15;i++){
 var a=table[i];var b=table[i+15];
 Kind mirrored=a.type==Kind.Left?Kind.Right:a.type==Kind.Heal?Kind.Guard:a.type;
 if(b.type!=mirrored||a.a.X+b.a.X!=Reef.Width||a.b.X+b.b.X!=Reef.Width||a.a.Y!=b.a.Y||a.b.Y!=b.b.Y||a.radius!=b.radius)
  throw new Exception("non-mirrored fixture "+i);
}
if(table[30].a.X!=Reef.Center||table[31].a.X!=Reef.Center)throw new Exception("center fixture moved");
for(int i=0;i<=10;i++){
 var g=new Dive(Reef.Layout(),42){state=Mode.Play};
 float top=g.pos.Y,leftmost=g.pos.X;g.Fire(i/10f);
 for(int j=0;j<240*12&&!g.ready&&g.state==Mode.Play;j++){
  g.Step(false,false);top=Math.Min(top,g.pos.Y);leftmost=Math.Min(leftmost,g.pos.X);
 }
 if(top>=145||leftmost>=330)throw new Exception("launch did not enter playfield at power "+i);
}
foreach(bool outside in new[]{false,true}){
 var g=new Dive(Reef.Layout(),42){state=Mode.Play,ready=false,save=1};
 g.pos=new System.Numerics.Vector2(outside?50:Reef.Center,Reef.DrainY+1);
 g.Step(false,false);
 if(!g.ready||g.drains!=1||g.save!=(outside?0:1)||g.hp!=(outside?130:117))throw new Exception("outlane save");
}
var lastEnemy=new Dive(Reef.Layout(),42){state=Mode.Play,kills=24,life=1,ready=false};
lastEnemy.pos=new System.Numerics.Vector2(210,236);lastEnemy.vel.Y=200;
lastEnemy.Step(false,false);
if(lastEnemy.state!=Mode.Clear||lastEnemy.Stage!=5||lastEnemy.Encounter!=5||lastEnemy.life!=0)throw new Exception("final goal");
Console.WriteLine("Mirrored cabinet, launch range, outlane save and clear state OK");
