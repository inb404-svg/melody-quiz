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

 bool full;Rect original;
 void Fullscreen(){
  if(!full){
   var scr=System.Windows.Forms.Screen.FromHandle(new System.Windows.Interop.WindowInteropHelper(this).Handle);
   var m=PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice;
   if(WindowState!=WindowState.Normal)WindowState=WindowState.Normal;
   original=new Rect(Left,Top,Width,Height);WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
   Left=scr.Bounds.Left*m.M11;Top=scr.Bounds.Top*m.M22;Width=scr.Bounds.Width*m.M11;Height=scr.Bounds.Height*m.M22;
  }else{
   WindowStyle=WindowStyle.SingleBorderWindow;ResizeMode=ResizeMode.CanResize;
   Left=original.Left;Top=original.Top;Width=original.Width;Height=original.Height;
  }
  full=!full;
 }
 void Save(){try{db.Save();}catch(Exception e){MessageBox.Show("Не удалось сохранить игру. Скопируйте всю папку в место с правом записи. "+e.Message);}}
 Quiz(bool test){
  db=Store.Load();Directory.CreateDirectory(Inbox);Title="Угадай мелодию";Background=Brushes.Black;
  Width=Math.Min(1280,SystemParameters.WorkArea.Width*.92);Height=Math.Min(Width*9/16+40,SystemParameters.WorkArea.Height*.94);
  WindowStartupLocation=WindowStartupLocation.CenterScreen;MinWidth=650;MinHeight=400;
  Content=new Viewbox{Child=c};PreviewKeyDown+=KeyPress;
  MouseRightButtonDown+=(s,e)=>{if(mode=="board"||mode=="answer")Cancel();};
  Closing+=(s,e)=>{Stop();clock.Stop();if(mode=="editor")Keyboard.ClearFocus();Save();};
  clock.Tick+=(s,e)=>Tick();Home();clock.Start();
  if(test){ShowInTaskbar=false;WindowStartupLocation=WindowStartupLocation.Manual;Left=-5000;Top=-5000;Loaded+=(s,e)=>Dispatcher.BeginInvoke(new Action(Check));}
 }
 [STAThread] public static int Main(string[] args){
  bool test=args.Contains("--check");
  if(test)Store.Dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Checks");
  using(var mutex=new System.Threading.Mutex(false,"Local\\MelodyQuiz"+(test?"Check":""))){
   if(!mutex.WaitOne(0)){MessageBox.Show("Игра уже запущена.");return 1;}
   try{return new Application().Run(new Quiz(test));}
   catch(Exception e){if(test)File.WriteAllText("failed.txt",e.ToString());else MessageBox.Show("Ошибка запуска. "+e.Message);return 1;}
  }
 }
 void Snap(string name){
  c.Measure(new Size(1440,810));c.Arrange(new Rect(0,0,1440,810));c.UpdateLayout();
  var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap(1440,810,96,96,PixelFormats.Pbgra32);
  bmp.Render(c);var enc=new System.Windows.Media.Imaging.PngBitmapEncoder();enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));
  using(var f=File.Create(Path.Combine(Store.Dir,name+".png")))enc.Save(f);
 }
 void Assert(bool value,string label){File.AppendAllText(Path.Combine(Store.Dir,"tests.txt"),(value?"OK ":"FAIL ")+label+"\r\n");if(!value)throw new Exception(label);}
 void Check(){
  try{
   File.WriteAllText(Path.Combine(Store.Dir,"tests.txt"),"");
   db.Rounds[0].Done.Clear();db.Current=0;
   Assert(db.Rounds.Count>=4&&db.Rounds.Take(4).SelectMany(r=>r.Songs).All(q=>q.Title!=""&&q.Artist!=""),"64 records");
   for(int i=0;i<3;i++){
    SwitchTheme(i);Assert(Store.Load().Theme==i,"persist theme "+i);
    Snap("home"+i);Begin(0,true);Tick();Snap("board"+i);Board(1,5);Reveal();Snap("answer"+i);Cancel();
   }
   SwitchTheme(0);Snap("home");SelectRound(false);Snap("select");Editor();Snap("editor");Edit(1);Snap("edit");
   string sample=Path.Combine(Store.Dir,"Music","GeneralUser.mp3");
   if(File.Exists(sample)){
    chooseFile(sample);saveSong();db=Store.Load();
    Assert(round.Songs[1].Ready()&&round.Songs[1].PathName()!=sample,"import portable copy");
    Begin(0,false);Board(0,1);Assert(active,"real round");Snap("play");Cancel();
   }
   Begin(0,true);Tick();Snap("board");Board(1);Board(1,5);Assert(active,"start");
   Toggle();Assert(paused&&!timer.IsRunning,"pause");Toggle();Assert(timer.IsRunning,"resume");
   Cancel();Assert(!active&&done.Count==0,"cancel");Board(0,0);duration=0;Tick();Assert(!active&&mode=="board"&&done.Count==0,"manual reveal after timeout");Toggle();Assert(active,"restart after timeout");
   Reveal();Snap("answer");Commit();Commit();Assert(done.Count==1&&round.Done.Count==0,"single commit rehearsal");
   Undo();Assert(done.Count==0,"undo");
   foreach(string path in Directory.GetFiles(Path.Combine(Store.Dir,"Music"))){
    double secs=Open(path);Stop();Play(path,.05,.4,false);
    Assert(active&&secs>.45,"play "+path);System.Threading.Thread.Sleep(120);Toggle();Toggle();Assert(active&&!paused,"resume file");Stop();
   }
   for(int i=0;i<16;i++){Board(i/4,i);Reveal();Commit();}
   Assert(mode=="finish","complete");Undo();Assert(mode=="board","undo finish");
   done=round.Done;demo=false;done.Add(4);Save();Assert(Store.Load().Rounds[0].Done.Contains(4),"persist");
   Undo();Assert(Store.Load().Rounds[0].Done.Count==0,"persist undo");
   Fullscreen();Fullscreen();Assert(!full,"window");
   Application.Current.Shutdown(0);
  }catch(Exception e){File.WriteAllText(Path.Combine(Store.Dir,"fail.txt"),e.ToString());Application.Current.Shutdown(2);}
 }

}
