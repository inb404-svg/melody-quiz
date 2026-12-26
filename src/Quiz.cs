using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Shapes;
using System.Windows.Input;
using System.Windows.Media.Effects;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Globalization;
using System.Diagnostics;
using System.Collections.Generic;
using Microsoft.Win32;
using Path=System.IO.Path;

public partial class Quiz:Window {
 Store db; Round round {get{return db.Rounds[db.Current];}}
 Canvas c=new Canvas{Width=1440,Height=810,ClipToBounds=true};
 DispatcherTimer clock=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(25)};
 const string pink="#F30D95",white="#FFFFFF",dim="#D0C8FF",dark="#170E40",aqua="#6CF8FF";
 static Color ColorOf(string s){return (Color)ColorConverter.ConvertFromString(s);}
 static Brush Ink(string s){return new SolidColorBrush(ColorOf(s));}
 static Brush Grad(params string[] colors){
  var g=new LinearGradientBrush{StartPoint=new Point(.5,0),EndPoint=new Point(.5,1)};
  for(int i=0;i<colors.Length;i++)g.GradientStops.Add(new GradientStop(ColorOf(colors[i]),(double)i/(colors.Length-1)));
  return g;
 }
 static Brush Shine(string a,string b){return new RadialGradientBrush(ColorOf(a),ColorOf(b)){GradientOrigin=new Point(.32,.23),RadiusX=.76,RadiusY=.8};}
 static DropShadowEffect Glow(string col,int radius){return new DropShadowEffect{BlurRadius=radius,Color=ColorOf(col),ShadowDepth=0,Opacity=.9};}
 T Put<T>(T el,double x,double y,double w,double h,Canvas parent=null) where T:FrameworkElement {
  el.Width=w;el.Height=h;Canvas.SetLeft(el,x);Canvas.SetTop(el,y);(parent??c).Children.Add(el);return el;
 }
 Border Box(double x,double y,double w,double h,Brush bg,double rad=18,string stroke=null,double sw=1,Canvas p=null){
  return Put(new Border{Background=bg,CornerRadius=new CornerRadius(rad),BorderBrush=stroke==null?null:Ink(stroke),BorderThickness=new Thickness(sw)},x,y,w,h,p);
 }
 Ellipse Oval(double x,double y,double w,double h,Brush bg,string stroke=null,double sw=1,Canvas p=null){
  return Put(new Ellipse{Fill=bg,Stroke=stroke==null?null:Ink(stroke),StrokeThickness=sw},x,y,w,h,p);
 }
 TextBlock Label(string s,double size,string color,bool bold=true){
  return new TextBlock{Text=s,Foreground=Ink(color),FontFamily=new FontFamily("Segoe UI"),FontWeight=bold?FontWeights.Bold:FontWeights.Normal,FontSize=size,TextAlignment=TextAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
 }
 Viewbox Txt(string s,double x,double y,double w,double h,double sz=26,string color=white,Canvas p=null,bool bold=true){
  var v=new Viewbox{Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly,Child=Label(s,sz,color,bold),IsHitTestVisible=false};
  return Put(v,x,y,w,h,p);
 }
 void Click(FrameworkElement el,Action go){
  el.Cursor=Cursors.Hand;el.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;if(e.ClickCount==1){if(Keyboard.FocusedElement is TextBox)Keyboard.ClearFocus();go();}};
  el.MouseEnter+=(s,e)=>el.Opacity=.84;el.MouseLeave+=(s,e)=>el.Opacity=1;
 }
 Border Btn(string title,double x,double y,double w,double h,Action go,bool primary=false,double sz=21){
  var b=Box(x,y,w,h,primary?Grad("#FF46B0","#DE007F"):Grad("#452186","#2D1964"),Math.Min(16,h/2),primary?"#FF9ED7":"#805BC7",1.5);
  if(!Modern){b.Background=primary?Grad("#E23F48","#A6072B"):Panel;b.BorderBrush=Ink(primary?TrimColor:"#8D9594");}
  b.Child=new Viewbox{Child=Label(title,sz,white),StretchDirection=StretchDirection.DownOnly,Margin=new Thickness(10,3,10,3)};
  Click(b,go);return b;
 }
 void Speaker(double cx){
  Box(cx-66,74,132,662,Grad("#EAC9FF","#755CA9","#372459","#A88AD0"),40,"#DBBCFF",3);
  Box(cx-60,83,120,644,Grad("#62518A","#1A103B","#392158"),33,"#392350",2);
  foreach(int i in new[]{0,1,2}){
   double r=new[]{40,51,69}[i],cy=new[]{177,338,563}[i];
   string[] cols={"#F7D8FF","#29174C","#051638","#1079FA","#271458","#FF1495","#341653","#FFD860"};
   double[] scales={1,.95,.89,.83,.73,.60,.38,.27};
   for(int n=0;n<8;n++){
    double d=r*scales[n];Oval(cx-d,cy-d,2*d,2*d,Shine(cols[n],n==7?"#AC3F03":n==5?"#BD007D":n==3?"#0725B1":"#100834"),n==5?"#FF79D4":"#776BAD",1.5);
   }
  }
  for(int j=-3;j<=3;j++)Box(cx+12*j-3,677,6,30,Ink("#190F36"),3);
 }
 void Stage(bool speakers){
  c.Children.Clear();if(Winter){WinterStage(speakers);return;}if(Retro){RetroStage();return;}c.Background=Grad("#090731","#27116B","#120837");
  Oval(39,-276,1362,1362,Shine("#4312BC","#110A4A"),"#226AF6",10);
  Oval(67,-248,1306,1306,null,"#1597FF",3).Effect=Glow("#209FFF",14);
  Oval(92,-223,1256,1256,Shine("#7520BB","#290B5E"),"#DF94FF",4);
  for(int i=0;i<37;i++){
   double a=i*Math.PI/36;foreach(int sign in new[]{-1,1})Oval(717+sign*663*Math.Cos(a),402+663*Math.Sin(a),6,6,Ink("#FFDC85"));
  }
  for(int i=0;i<36;i++){
   double a=(i+.5)*Math.PI*2/36;
   Oval(715+651*Math.Cos(a),400+651*Math.Sin(a),10,10,Ink("#FFD483")).Effect=Glow("#FA8918",12);
  }
  if(speakers){Speaker(72);Speaker(1368);}
 }
 void Pop(FrameworkElement el){
  var tr=new ScaleTransform();el.RenderTransformOrigin=new Point(.5,.5);el.RenderTransform=tr;
  var a=new DoubleAnimation(.72,1,TimeSpan.FromSeconds(.32)){EasingFunction=new BackEase{Amplitude=.45,EasingMode=EasingMode.EaseOut}};
  tr.BeginAnimation(ScaleTransform.ScaleXProperty,a);tr.BeginAnimation(ScaleTransform.ScaleYProperty,a);
 }
 Canvas Note(double x,double y,int points,bool dead=false){
  Canvas n=Put(new Canvas{Background=Brushes.Transparent},x,y,152,132);
  if(!Modern){SpecialNote(n,points);if(dead){n.Opacity=.17;n.IsHitTestVisible=false;}return n;}
  var body=Grad("#FF89DC","#FF249F","#E30080","#970360");
  var stem=Box(101,8,16,85,Grad("#FF3DB9","#EC007F"),8,"#FFBFF0",2,n);
  Box(105,13,3,56,Ink("#FFA5DE"),2,null,0,n);
  var ball=Oval(25,65,92,60,body,"#FFBDE8",2,n);
  Oval(38,73,28,10,Ink("#B0FFFFFF"),null,0,n);
  if(points>0){
   ball.Stroke=stem.BorderBrush=Ink(white);ball.StrokeThickness=stem.BorderThickness.Left+2;
   Txt(points.ToString(),30,70,81,48,33,white,n);
   n.Effect=Glow(pink,22);Pop(n); n.LayoutTransform=new ScaleTransform(1.16,1.16);Canvas.SetLeft(n,x-12);Canvas.SetTop(n,y-10);
  }
  if(dead){n.Opacity=.17;n.IsHitTestVisible=false;}
  return n;
 }
 string mode="";
 void Home(){
  Stop();mode="home";Stage(true);
  for(int j=0;j<5;j++)Box(136,210+j*13,1168,3,Ink("#528DD5FF"),1);
  Note(186,159,0);Note(1102,159,0);
  Txt("УГАДАЙ",330,65,780,108,93,"#FFF4C6").Effect=Glow(Modern?pink:"#D69437",22);
  Txt("МЕЛОДИЮ",275,159,890,164,133).Effect=Glow(Modern?pink:"#BA3134",26);
  Box(455,359,530,320,Modern?Ink("#E21B1048"):Panel,32,Modern?"#905BCF":TrimColor,2);
  Btn("Начать игру",492,394,456,77,()=>SelectRound(false),true,30);
  Btn("Редактор туров",492,486,456,65,()=>SelectRound(true),false,25);
  Btn("Настройки",492,566,456,65,Settings,false,25);
  ThemeBar();Btn("Выход",1250,Modern?24:747,155,48,Close);
  Txt("F11   •   На весь экран",420,741,600,38,19,dim);
 }
 int page;
 void Header(string title,Action back){
  Stage(false);Btn("‹   Назад",40,32,158,52,back);Txt(title,225,17,990,78,42);
 }
 void SelectRound(bool edit,int first=-1){
  Stop();mode=edit?"chooseEdit":"choose";Header(edit?"Редактор туров":"Выберите тур",Home);
  page=first<0?db.Current/4:first;
  for(int j=0;j<4 && j+page*4<db.Rounds.Count;j++){
   int k=j+page*4;var r=db.Rounds[k];int count=r.Songs.Count(z=>z.Ready());int y=125+j*137;
   Box(160,y,1120,119,Modern?Ink("#E4190F48"):Panel,20,Modern?"#7F4FCB":TrimColor,2);
   Txt("ТУР "+(k+1),183,y+16,133,85,27,aqua);
   Txt(r.Name,333,y+11,485,53,32);
   Txt("С музыкой   "+count+" / 16     ·     Сыграно   "+r.Done.Count,323,y+65,505,34,19,dim);
   if(edit)Btn("Изменить",891,y+25,350,68,()=>{db.Current=k;Editor();},true);
   else{
    Btn("Репетиция",844,y+30,183,59,()=>Begin(k,true));
    Btn(count==0?"Нет файлов":!r.Songs.Where((q,idx)=>q.Ready()&&!r.Done.Contains(idx)).Any()?"Заново":r.Done.Count>0?"Продолжить":"Играть",1040,y+30,214,59,()=>{if(count>0)Begin(k,false);else MessageBox.Show("Привяжите запись в редакторе или выберите «Репетиция».");},count>0);
   }
  }
  if(edit)Btn("+  Добавить тур",519,704,402,63,()=>{db.Rounds.Add(new Round{Name="Новый тур"});db.Current=db.Rounds.Count-1;Save();Editor();},true);
  else Txt("Репетиция идёт без звука и не меняет результаты игры",250,700,940,60,22,dim);
  if(page>0)Btn("‹  Ранее",150,710,160,52,()=>SelectRound(edit,page-1));
  if((page+1)*4<db.Rounds.Count)Btn("Далее  ›",1130,710,160,52,()=>SelectRound(edit,page+1));
 }
}
