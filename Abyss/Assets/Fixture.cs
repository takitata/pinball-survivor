using UnityEngine;
using V=System.Numerics.Vector2;

public class Fixture:MonoBehaviour {
 public Kind kind;
 public float radius;
 public Piece Read(){
  Vector3 a=transform.position,b=transform.GetChild(0).position;
  return new Piece(kind,new V(a.x,-a.y),new V(b.x,-b.y),radius);
 }
 void OnDrawGizmos(){
  if(transform.childCount==0)return;
  Gizmos.color=kind==Kind.Rail?Color.cyan:Color.yellow;
  Gizmos.DrawWireSphere(transform.position,radius);
  Gizmos.DrawLine(transform.position,transform.GetChild(0).position);
 }
}
