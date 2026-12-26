using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

public partial class Quiz {
 bool Winter { get {return db.Theme==0;} }
 bool Retro { get {return db.Theme==1;} }
 bool Modern { get {return !Winter && !Retro;} }
 string TrimColor { get {return Modern?"#FF8ADE":"#FFCF78";} }
 Brush Panel {get{return Winter?Grad("#104754","#073040"):Retro?Grad("#30303B","#12121A"):Grad("#452186","#2D1964");}}
 void SwitchTheme(int n){
  db.Theme=n; Save(); Home();
 }
 void ThemeBar(){
  string[] names={"Новый год","90-е","Студия 2005"};
  for(int j=0;j<3;j++){
   int index=j;
   Btn(names[j],416+205*j,689,194,49,()=>SwitchTheme(index),db.Theme==j,20);
  }
 }
 void Bulb(double x,double y,int index,bool chase,Canvas host=null){
  var e=Oval(x-5,y-5,10,10,Shine("#FFFFFF","#FF9318"),"#FFCF66",1,host);
  if(!chase)return;
  var pulse=new DoubleAnimation(.32,1,TimeSpan.FromSeconds(.57)){
   AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,BeginTime=TimeSpan.FromSeconds(.095*(index%12))
  };
  e.BeginAnimation(OpacityProperty,pulse);
 }
 void RetroStage(){
  c.Background=Grad("#352747","#120F1C","#332746");
  Box(16,54,1408,657,Ink("#0A0B11"),41,"#A50A24",15).Effect=Glow("#F31939",19);
  for(int i=0;i<67;i++){Bulb(60+20*i,54,i,true);Bulb(60+20*i,711,66-i,true);}
  for(int j=0;j<29;j++){Bulb(16,100+20*j,28-j,true);Bulb(1424,100+20*j,j,true);}
  foreach(int x in new[]{71,1369}){
   for(int i=0;i<17;i++){
    int y=134+i*31;
    Box(x-15,y,30,15,Grad("#1C161D","#493644"),4,"#76605F");
   }
  }
 }
 void Snowflake(double x,double y,double size){
  var geo=new StreamGeometry();
  using(var g=geo.Open()){
   for(int k=0;k<6;k++){
    double a=Math.PI*k/3;
    Vector v=new Vector(Math.Cos(a)*size,Math.Sin(a)*size);
    Point center=new Point(x,y);
    g.BeginFigure(center,false,false);g.LineTo(center+v,true,false);
    foreach(int sign in new[]{-1,1}){
     g.BeginFigure(center+.56*v,false,false);
     g.LineTo(center+.81*v+new Vector(-v.Y,v.X)*(.23*sign),true,false);
    }
   }
  }
  geo.Freeze();
  c.Children.Add(new Path{Data=geo,Stroke=Ink("#8ADAF8FF"),StrokeThickness=size*.068,IsHitTestVisible=false});
 }
 void WinterStage(bool show){
  c.Background=new RadialGradientBrush(ColorOf("#165663"),ColorOf("#03182D")){RadiusX=.75,RadiusY=.8};
  var rng=new Random(85);
  for(int i=0;i<185;i++){
   double x=rng.Next(1440),y=rng.Next(810),d=rng.Next(2,7);
   var flake=Oval(x,y,d,d,Ink("#9FD8F6FF"));
   if(i%4==0)flake.BeginAnimation(Canvas.TopProperty,new DoubleAnimation(y,y+65,TimeSpan.FromSeconds(4+i%6)){RepeatBehavior=RepeatBehavior.Forever,AutoReverse=true});
  }
  if(!show)return;
  foreach(int side in new[]{0,1}){
   for(int k=0;k<3;k++){
    double x=side==0?35+39*k:1405-39*k;
    double y=new[]{186,317,130}[k];
    double r=k==1?39:25;
    Box(x-1,0,2,y,Ink("#F4D59E"),0);
    Box(x-8,y-r-8,16,13,Grad("#FFE1A6","#BD6E27"),3);
    Oval(x-r,y-r,2*r,2*r,k==1?Shine("#FF7778","#940027"):Shine("#FFF7BC","#CB741A"),"#FFE9B1",1.3);
    Snowflake(x,y,r*.58);
   }
   for(int i=0;i<4;i++)Snowflake(side==0?50+43*(i%2):1390-43*(i%2),420+i*84,17+i*3);
   for(int i=side==0&&mode=="board"&&demo?9:0;i<19;i++){
    int x=side==0?i*26:1440-i*26;
    int y=(int)(9+29*Math.Sin(i*.176));
    if(i>0)Box(x-(side==0?26:0),y,26,2,Ink("#D6B271"),1);
    var b=Oval(x-6,y,12,16,Ink(i%3==0?"#FF4260":i%3==1?"#FFE6A5":"#7EFFF8"));
    b.Effect=Glow(i%3==0?"#FF234B":"#FFCF85",15);
   }
  }
  if(mode=="home"){
   for(int i=0;i<3;i++){Snowflake(206+i*71,470+i*70,39-i*6);Snowflake(1234-i*71,470+i*70,39-i*6);}
  }
 }
 void SpecialNote(Canvas n,int points){
  if(Retro){
   var hook=new Path{Data=Geometry.Parse("M 103,79 L 103,36 Q 103,5 138,19 L 134,33 Q 117,26 117,45 L 117,80 Z"),Fill=Ink("#896AAD"),Stroke=Ink("#F12838"),StrokeThickness=6};
   n.Children.Add(hook);
   Oval(12,48,110,78,Grad("#967BC0","#55467B"),"#EC1935",8,n);
   Box(32,68,70,38,Ink("#220B1C"),5,"#60253D",2,n);
   for(int i=0;i<20;i++){
    double a=i*Math.PI/10;
    Oval(64+51*Math.Cos(a),84+35*Math.Sin(a),6,6,Ink("#FFDF81"),null,0,n);
   }
   foreach(int x in new[]{106,120,134})Oval(x-3,x==106?23:13,6,6,Ink("#FFE385"),null,0,n);
   if(points>0)Txt(points.ToString(),34,66,66,40,30,"#FF4B33",n).Effect=Glow("#FF1928",8);
  }else{
   Box(100,6,16,85,Grad("#FFEFB1","#DB8B26"),8,"#FFF9D1",2,n);
   Oval(23,51,95,78,Shine("#FF7874","#8A032B"),"#FFDA80",3,n);
   Box(57,44,26,11,Grad("#FFF3A6","#C1781B"),3,null,0,n);
   if(points==0)Txt("❄",30,55,80,66,48,"#FFF3C5",n);
   else Txt(points.ToString(),27,58,87,61,36,white,n);
  }
  if(points>0){n.Effect=Glow("#FFC434",24);Pop(n);}
 }
}
