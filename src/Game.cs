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

 bool demo;List<int> done;int row=-1,slot=-1,lit=-1;
 Border[] plaques=new Border[4];Canvas[] notes=new Canvas[16];
 DateTime next;
 bool Available(int i){return !done.Contains(i)&&(demo||round.Songs[i].Ready());}
 bool Has(int r){return Enumerable.Range(r*4,4).Any(Available);}
 void Begin(int k,bool practice){
  db.Current=k;demo=practice;done=demo?new List<int>():round.Done;
  if(!demo){
   if(!Enumerable.Range(0,16).Any(Available)){
    if(MessageBox.Show("Начать этот тур заново?","Угадай мелодию",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
    done.Clear();
   }
   Save();
  }
  Board();
 }
 void Board(int category=-1,int index=-1){
  Stop();mode="board";row=category;slot=index;lit=-1;next=DateTime.MinValue;
  Stage(true);
  Txt("ТУР "+(db.Current+1)+"    /    "+round.Name.ToUpperInvariant(),276,5,888,49,26);
  if(demo)Txt("РЕПЕТИЦИЯ",6,4,225,47,18,aqua);
  for(int r=0;r<4;r++){
   int rr=r,y=64+162*r;
   if(!Retro)Box(142,y,1156,155,Winter?Grad("#EC104450","#EB0A253E"):Grad("#883D137E","#AF270761"),21,Winter?"#3D7D84":"#7440B0");
   for(int l=0;l<5;l++)Box(514,y+60+9*l,747,3,Ink("#F0F6EFFF"),1);
   var p=plaques[r]=Box(166,y+23,330,109,Retro?Grad("#FFDD64","#FFAF17"):Winter?Grad("#CC324B","#890F2D"):Grad("#FF328C","#EA007B","#B10771"),Retro?4:16,TrimColor,2);
   var title=round.Names[r].ToUpperInvariant();
   if(title.Length>13 && title.Contains(" ")){
    int split=Enumerable.Range(0,title.Length).Where(q=>title[q]==' ').OrderBy(q=>Math.Abs(q-title.Length/2)).First();
    title=title.Substring(0,split)+"\n"+title.Substring(split+1);
   }
   var label=Label(title,34,Retro?"#20101A":white);
   if(Retro){label.FontFamily=new FontFamily("Georgia");label.FontStyle=FontStyles.Italic;}
   p.Child=new Viewbox{Child=label,StretchDirection=StretchDirection.DownOnly,Margin=new Thickness(10,4,10,4)};
   if(!Has(r))p.Opacity=.32;
   else if(index<0)Click(p,()=>Board(rr));
   for(int j=0;j<4;j++){
    int k=r*4+j;var n=notes[k]=Note(530+j*187,y+9,k==slot?round.Songs[k].Points:0,!Available(k));
    if(index<0 && Available(k))Click(n,()=>Board(k/4,k));
    if(k==slot)Click(n,Toggle);else if(index>=0&&Available(k))n.Opacity=.5;
   }
  }
  if(row>=0)Light(row);
  if(slot<0){
   if(!Enumerable.Range(0,16).Any(Available)){Finish();return;}
   Btn("‹  Туры",35,735,142,48,()=>SelectRound(false));
   if(done.Count>0)Btn("Отменить ход",1168,735,225,48,Undo);
   if(row>=0)Txt("Выберите ноту",500,733,440,48,22,dim);
  }else{
   Btn("Отмена",40,737,152,50,()=>Board());
   Btn("Повтор",314,737,163,50,Replay);
   playBtn=Btn("Пауза",490,737,192,50,Toggle);
   Btn("Показать ответ",834,737,276,50,Reveal,true);
   Box(270,718,900,6,Ink("#593491"),3);
   progress=Box(270,718,900,6,Ink(aqua),3);
   counter=Put(Label("",24,white),695,735,122,50);
   Replay();
  }
 }
 Border playBtn,progress;TextBlock counter;
 void Light(int r){
  if(lit>=0){plaques[lit].Effect=null;plaques[lit].BorderBrush=Ink(TrimColor);plaques[lit].BorderThickness=new Thickness(2);}
  lit=r;var b=plaques[r];b.BorderBrush=Ink(white);b.BorderThickness=new Thickness(5);b.Effect=Glow(Modern?"#FF74EB":"#FFD465",31);
  if(row>=0 && slot<0)for(int j=r*4;j<r*4+4;j++)if(Available(j))
   notes[j].BeginAnimation(OpacityProperty,new DoubleAnimation(.55,1,TimeSpan.FromSeconds(.57)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever});
 }
 void Replay(){var s=round.Songs[slot];Play(s.PathName(),s.Start,Math.Min(s.Length,db.Limit),demo);}
 void Reveal(){
  Stop();mode="answer";var q=round.Songs[slot];
  Box(0,0,1440,810,Ink("#DF0A0426"),0);
  Canvas a=Put(new Canvas(),130,120,1180,570);
  Box(0,0,1180,570,Modern?Grad("#641BB0","#310D76","#1C0C53"):Panel,49,TrimColor,4,a).Effect=Glow(Modern?pink:TrimColor,40);
  Txt(q.Points+"  ОЧКОВ",300,35,580,80,40,"#FFDC74",a);
  Txt(q.Artist,48,150,1084,90,58,aqua,a);
  string title=q.Title;
  if(title.Length>24 && title.Contains(" ")){
   int j=Enumerable.Range(0,title.Length).Where(k=>title[k]==' ').OrderBy(k=>Math.Abs(k-title.Length/2)).First();
   title=title.Remove(j,1).Insert(j,"\n");
  }
  Txt(title,52,244,1076,213,83,white,a);
  Txt("Вернуться к табло   ›",240,481,700,54,24,dim,a);
  Pop(a);Click(a,Commit);
 }
 void Commit(){if(mode!="answer")return;if(!done.Contains(slot))done.Add(slot);if(!demo)Save();Board();}
 void Undo(){if(done.Count>0)done.RemoveAt(done.Count-1);if(!demo)Save();Board();}
 void Finish(){
  mode="finish";Box(0,0,1440,810,Ink("#DA10052F"),0);
  Txt(done.Count==16?"Тур завершён!":"Все доступные ноты сыграны",145,194,1150,115,74);
  Txt("Сыграно   "+done.Count+" из 16",300,310,840,75,35,aqua);
  Btn("К выбору тура",498,440,444,75,()=>SelectRound(false),true,29);
  Btn("Отменить ход",498,538,444,60,Undo);
 }
 void Cancel(){
  if(mode=="home"){if(full)Fullscreen();return;}
  if(mode=="board"||mode=="answer"){if(row>=0)Board();else SelectRound(false);}
  else if(mode=="finish")SelectRound(false);
  else if(mode=="edit")Editor();
  else if(mode=="editor"){Save();SelectRound(true);}
  else Home();
 }
 void KeyPress(object o,KeyEventArgs e){
  if(e.Key==Key.F11){if(!e.IsRepeat)Fullscreen();e.Handled=true;return;}
  if(e.Key==Key.Escape){if(!e.IsRepeat)Cancel();e.Handled=true;return;}
  if(mode!="answer"&&mode!="board"&&mode!="finish")return;
  e.Handled=true;if(e.IsRepeat)return;
  if(e.Key==Key.Enter){if(mode=="answer")Commit();else if(slot>=0)Reveal();}
  else if(e.Key==Key.Z && Keyboard.Modifiers==ModifierKeys.Control && slot<0)Undo();
  else if(mode=="board"&&slot>=0){if(e.Key==Key.Space)Toggle();if(e.Key==Key.R)Replay();}
 }

}
