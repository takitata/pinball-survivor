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
 public const float Width=420, Height=680, Center=210, BallRadius=9, DrainY=666, OutlaneOffset=100;
 public static List<Piece> Layout(){
  var pieces=new List<Piece>();
  void Add(Kind kind,float x,float y,float r,float dx=0,float dy=0){
   V a=new V(x,y);
   pieces.Add(new Piece(kind,a,a+new V(dx,dy),r));
  }
  // One mirrored construction: the line segments are both art and collision geometry.
  // The only intentional asymmetry is the right-hand shooter lane.
  foreach(int s in new[]{-1,1}){
   void Wall(float x,float y,float u,float v)=>Add(Kind.Rail,Center+s*x,y,5,s*(u-x),v-y);
   Wall(0,24,110,24); Wall(110,24,152,35); Wall(152,35,183,65);
   Wall(183,65,194,110); Wall(194,110,194,659);
   Wall(155,488,150,535); Wall(150,535,98,565);
   Wall(142,140,142,270); Wall(142,270,116,316);
   Wall(136,391,100,463); Wall(100,463,127,452); Wall(127,452,136,391);
   Add(s<0?Kind.Left:Kind.Right,Center+s*98,565,9,-s*78,34);
   Add(s<0?Kind.Heal:Kind.Guard,Center+s*168,201,12);
   Add(Kind.Pearl,Center+s*86,151,24);
  }
  Add(Kind.Pearl,Center,81,18);
  Add(Kind.Enemy,Center,278,34);
  Add(Kind.Launch,Center+166,410,BallRadius);
  return pieces;
 }
}
