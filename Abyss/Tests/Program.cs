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
