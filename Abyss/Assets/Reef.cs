using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

public enum Kind { Rail, Pearl, Heal, Guard, Left, Right, Enemy, Launch }
public class Piece {
 public Kind type;
 public V a,b;
 public float radius, flash;
 public Piece(Kind t,V start,V end,float r){type=t;a=start;b=end;radius=r;}
}
public static class Reef {
 public static List<Piece> Layout(){
  var pieces=new List<Piece>();
  void Add(Kind kind,float x,float y,float r,float dx=0,float dy=0){
   V a=new V(x,y);
   pieces.Add(new Piece(kind,a,a+new V(dx,dy),r));
  }
  foreach(int s in new[]{-1,1}){
   void Wall(float x,float y,float u,float v)=>Add(Kind.Rail,210+s*x,y,5,s*(u-x),v-y);
   Wall(0,21,108,21); Wall(108,21,164,51); Wall(164,51,198,119);
   Wall(198,119,198,463); Wall(198,463,198,665); Wall(165,488,160,530); Wall(160,530,98,567);
   Wall(146,156,146,270); Wall(146,270,119,316);
   Wall(137,401,103,472); Wall(103,472,131,461); Wall(131,461,137,401);
   Add(s<0?Kind.Left:Kind.Right,210+s*98,567,9,-s*78,34);
   Add(s<0?Kind.Heal:Kind.Guard,210+s*172,201,12);
   Add(Kind.Pearl,210+s*86,144+(s+1)*21,24);
  }
  Add(Kind.Pearl,208,76,18);
  Add(Kind.Enemy,210,278,34);
  Add(Kind.Launch,381,397,9);
  return pieces;
 }
}
