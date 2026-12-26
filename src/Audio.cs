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

 [System.Runtime.InteropServices.DllImport("winmm.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
 static extern int mciSendString(string command,System.Text.StringBuilder result,int len,IntPtr callback);
 string Cmd(string s){
  var b=new System.Text.StringBuilder(256);
  int err=mciSendString(s,b,256,IntPtr.Zero);
  if(err!=0)throw new IOException("Ошибка воспроизведения "+err+". Попробуйте MP3 или WAV.");
  return b.ToString();
 }
 bool opened,active,paused,silent;double duration,begin;Stopwatch timer=new Stopwatch();
 void Stop(){
  timer.Reset();if(opened)mciSendString("close melody",null,0,IntPtr.Zero);
  opened=false;active=paused=false;
 }
 double Open(string path){
  string ext=Path.GetExtension(path).ToLowerInvariant();
  Cmd("open \""+path+"\" type "+(ext==".wav"?"waveaudio":ext==".mid"||ext==".midi"?"sequencer":"mpegvideo")+" alias melody");
  opened=true;Cmd("set melody time format milliseconds");
  if(ext==".mp3")Cmd("setaudio melody volume to "+(int)(1000*db.Volume));
  return double.Parse(Cmd("status melody length"),CultureInfo.InvariantCulture)/1000;
 }
 void Play(string path,double start,double len,bool rehearsal){
  Stop();silent=rehearsal;begin=start;duration=len;
  try{
   if(!silent){
    var total=Open(path);duration=Math.Min(len,total-start);
    if(duration<.05)throw new IOException("Начало фрагмента за пределами записи.");
    Cmd("play melody from "+(int)(1000*start)+" to "+(int)((start+duration)*1000));
   }
   timer.Restart();active=true;PlaybackLabel("Пауза");
  }catch(Exception ex){Stop();PlaybackLabel("Повтор");MessageBox.Show(ex.Message);}
 }
 void PlaybackLabel(string text){
  if(mode=="board"&&slot>=0)((Viewbox)playBtn.Child).Child=Label(text,21,white);
  if(mode=="edit")((Viewbox)preview.Child).Child=Label(active?"Стоп":"Прослушать",21,white);
 }
 void Toggle(){
  if(!active){Replay();return;}
  if(timer.Elapsed.TotalSeconds>=duration){Stop();PlaybackLabel("Повтор");return;}
  try{
   if(paused){
    if(opened)Cmd("play melody from "+(int)((begin+timer.Elapsed.TotalSeconds)*1000)+" to "+(int)((begin+duration)*1000));
    timer.Start();
   }else{if(opened)Cmd("pause melody");timer.Stop();}
   paused=!paused;PlaybackLabel(paused?"Продолжить":"Пауза");
  }catch(Exception ex){Stop();PlaybackLabel("Повтор");MessageBox.Show(ex.Message);}
 }
 void Tick(){
  if(mode=="board"&&row<0&&DateTime.Now>=next){
   next=DateTime.Now.AddSeconds(db.Interval);
   for(int i=1;i<=4;i++){int j=(lit+i)%4;if(Has(j)){Light(j);break;}}
  }
  if(!active)return;
  double elapsed=timer.Elapsed.TotalSeconds,left=Math.Max(0,duration-elapsed);
  if(mode=="board"){
   progress.Width=900*left/duration;counter.Text=left.ToString("0.0")+" с";
  }else if(mode=="edit")previewTime.Text=(begin+Math.Min(duration,elapsed)).ToString("0.0")+" с";
  if(left<=0){Stop();PlaybackLabel("Повтор");}
 }

}
