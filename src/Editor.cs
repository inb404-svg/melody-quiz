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

 TextBox Field(string text,double x,double y,double w,double h=54){
  return Put(new TextBox{Text=text,FontSize=22,MaxLength=150,Padding=new Thickness(10,4,10,4),VerticalContentAlignment=VerticalAlignment.Center,Foreground=Ink(white),CaretBrush=Ink(aqua),Background=Ink(Modern?"#1C103D":"#081620"),BorderBrush=Ink("#9371DD")},x,y,w,h);
 }
 double Number(TextBox field,double min,double max){
  double value;
  if(!double.TryParse(field.Text.Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out value)||double.IsNaN(value)||value<min||value>max)throw new IOException("Введите число от "+min+" до "+max);
  return value;
 }
 static string Inbox {get{return Path.Combine(Directory.GetParent(Store.Dir).FullName,"Новые мелодии");}}
 void ShowInbox(){
  try{Directory.CreateDirectory(Inbox);Process.Start("explorer.exe","\""+Inbox+"\"");}
  catch(Exception e){MessageBox.Show(e.Message);}
 }
 string Audit(){
  var missing=new List<string>();int total=0;
  Stop();
  for(int r=0;r<db.Rounds.Count;r++){
   var pack=db.Rounds[r];
   for(int i=0;i<16;i++){
    var s=pack.Songs[i];total++;
    try{
     if(!s.Ready()||Open(s.PathName())-s.Start<.05||s.Length<=0)
      throw new IOException();
    }catch(Exception){missing.Add("Тур "+(r+1)+"  •  "+pack.Names[i/4]+"  •  нота "+(i%4+1));}
    finally{Stop();}
   }
  }
  return "Записи открываются: "+(total-missing.Count)+" из "+total+
   (missing.Count==0?"\nПроверьте звук на колонках через «Прослушать».":"\n\nПроверьте в редакторе:\n"+string.Join("\n",missing.Take(12))+(missing.Count>12?"\nИ ещё "+(missing.Count-12):""));
 }
 void Settings(){
  mode="settings";Header("Настройки",Home);
  Box(245,143,950,520,Modern?Ink("#EE190D40"):Panel,30,Modern?"#8554C3":TrimColor);
  string[] names={"Максимум на мелодию, с","Смена подсветки, с","Громкость MP3, %"};
  double[] values={db.Limit,db.Interval,db.Volume*100};
  var inputs=new TextBox[3];
  for(int j=0;j<3;j++){
   Txt(names[j],293,195+92*j,545,57,26);
   inputs[j]=Field(values[j].ToString("0.##"),885,195+92*j,172);
  }
  Txt("WAV и MIDI используют громкость Windows",309,467,822,45,20,dim);
  Btn("Проверить записи",314,553,386,71,()=>{
   string result;
   try{Mouse.OverrideCursor=Cursors.Wait;result=Audit();}finally{Mouse.OverrideCursor=null;}
   MessageBox.Show(this,result,"Проверка записей");
  });
  Btn("Сохранить",739,553,386,71,()=>{
   try{double l=Number(inputs[0],1,15),speed=Number(inputs[1],.2,5),v=Number(inputs[2],0,100);
    db.Limit=l;db.Interval=speed;db.Volume=v/100;Save();Home();
   }catch(Exception ex){MessageBox.Show(ex.Message);}
  },true);
 }
 void Editor(){
  Stop();mode="editor";Header("Редактор  /  Тур "+(db.Current+1),()=>{Save();SelectRound(true);});
  var r=round;
  var name=Field(r.Name,40,120,315);
  name.TextChanged+=(s,e)=>{if(name.Text.Trim()!="")r.Name=name.Text.Trim();};
  for(int j=0;j<4;j++)Txt("НОТА  "+(j+1),375+258*j,117,244,56,22,aqua);
  for(int i=0;i<4;i++){
   int a=i,y=191+i*122;
   var f=Field(r.Names[i],40,y+22,315,62);
   f.TextChanged+=(s,e)=>{if(f.Text.Trim()!="")r.Names[a]=f.Text.Trim();};
   for(int j=0;j<4;j++){
    int k=i*4+j,x=375+j*258;var z=r.Songs[k];bool ok=z.Ready();
    var b=Box(x,y,244,108,Modern?Grad("#3D2479","#23104F"):Panel,14,ok?aqua:"#8958CA",2);
    string caption=z.Title;
    if(caption.Length>22&&caption.Contains(" ")){
     int m=Enumerable.Range(0,caption.Length).Where(t=>caption[t]==' ').OrderBy(t=>Math.Abs(t-caption.Length/2)).First();
     caption=caption.Remove(m,1).Insert(m,"\n");
    }
    Txt(caption==""?"+  Мелодия":caption,x+10,y+1,224,48,20);
    Txt(z.Artist,x+10,y+47,224,25,17,dim);
    Txt((ok?"●  Есть звук":z.File==""?"+  Файл":"!  Файл не найден")+"    ·    "+z.Points,x+7,y+71,230,30,17,ok?aqua:"#FFD78A");
    Click(b,()=>Edit(k));
   }
  }
  Btn("Сбросить ходы",40,712,258,58,()=>{if(MessageBox.Show("Вернуть все ноты этого тура?","Игра",MessageBoxButton.YesNo)==MessageBoxResult.Yes){r.Done.Clear();Save();}});
  Btn("Папка «Новые мелодии»",320,711,318,60,ShowInbox);
  Txt("Выберите ноту, чтобы привязать файл",650,706,494,70,20,dim);
  Btn("Готово",1160,708,234,64,()=>{Keyboard.ClearFocus();Save();SelectRound(true);},true);
 }
 Action<string> chooseFile;Action saveSong;
 Border preview;TextBlock previewTime;
 void Edit(int k){Save();
  mode="edit";Header(round.Names[k/4]+"   /   Нота "+(k%4+1),Editor);
  var z=round.Songs[k];string path=z.File==""?"":z.PathName();
  Box(154,111,1132,642,Modern?Ink("#F51B1049"):Panel,27,Modern?"#9E70D3":TrimColor);
  Txt("Исполнитель",195,149,235,56,23);var artist=Field(z.Artist,448,149,766);
  Txt("Название",195,227,235,56,23);var title=Field(z.Title,448,227,766);
  var filename=Txt(path==""?"MP3, WAV или MIDI":Path.GetFileName(path),464,306,590,53,21,dim);
  var start=Field(z.Start.ToString("0.###"),234,478,180);
  var length=Field(z.Length.ToString("0.###"),501,478,170);
  var points=Field(z.Points.ToString(),771,478,164);
  var slider=Put(new Slider{Minimum=0,Maximum=200,SmallChange=.1,LargeChange=5,IsMoveToPointEnabled=true},231,384,958,38);
  Action<string> load=src=>{
   Stop();PlaybackLabel("");
   try{double total=Open(src);Stop();slider.Maximum=Math.Max(0,total-.1);
    path=src;((TextBlock)filename.Child).Text=Path.GetFileName(src)+"   ·   "+total.ToString("0.0")+" с";
   }catch(Exception ex){Stop();MessageBox.Show(ex.Message);}
  };
  preview=Btn("Прослушать",222,573,242,58,()=>{
   if(active){Stop();PlaybackLabel("");return;}
   if(!File.Exists(path)){MessageBox.Show("Сначала выберите запись.");return;}
   try{Play(path,Number(start,0,slider.Maximum),Math.Min(db.Limit,Number(length,.1,15)),false);}
   catch(Exception ex){MessageBox.Show(ex.Message);}
  });
  previewTime=Put(Label("",24,aqua),473,570,158,58);
  if(File.Exists(path))load(path);
  slider.Value=z.Start;
  slider.ValueChanged+=(s,e)=>{start.Text=slider.Value.ToString("0.##");if(active){Stop();PlaybackLabel("");}};
  chooseFile=selected=>{
   load(selected);if(path!=selected)return;
   slider.Value=0;start.Text="0";
   string[] pair=Path.GetFileNameWithoutExtension(path).Split(new[]{" - "," — "},2,StringSplitOptions.None);
   if(pair.Length==2&&pair.All(t=>!string.IsNullOrWhiteSpace(t))){
    if((artist.Text==""&&title.Text=="")||MessageBox.Show("Заполнить карточку из имени файла?\n"+pair[0]+" — "+pair[1],"Замена записи",MessageBoxButton.YesNo)==MessageBoxResult.Yes){
     artist.Text=pair[0].Trim();title.Text=pair[1].Trim();
    }
   }else if(title.Text=="")title.Text=pair.Last();
  };
  Btn("Выбрать файл",220,304,230,55,()=>{
   Stop();PlaybackLabel("");var dlg=new OpenFileDialog{InitialDirectory=Inbox,RestoreDirectory=true,Filter="Аудио|*.mp3;*.wav;*.mid;*.midi"};
   if(dlg.ShowDialog()==true)chooseFile(dlg.FileName);
  },true);
  Btn("Убрать",1073,306,142,52,()=>{Stop();PlaybackLabel("");path="";((TextBlock)filename.Child).Text="Без файла";slider.Value=0;start.Text="0";});
  Txt("Начало, с",214,420,220,48,20,dim);Txt("Длина, с",472,420,230,48,20,dim);Txt("Очки",741,420,222,48,20,dim);
  Btn("Запомнить позицию",953,477,244,54,()=>{if(active){double pos=begin+timer.Elapsed.TotalSeconds;Stop();PlaybackLabel("");slider.Value=pos;start.Text=slider.Value.ToString("0.##");}});
  Txt("Длина до 15 с. Можно вводить доли секунды.",631,565,560,71,20,dim);
  saveSong=()=>{
   Stop();PlaybackLabel("");
   try{
    double t=Number(start,0,File.Exists(path)?slider.Maximum:99999),l=Number(length,.1,15);
    int pts;if(!int.TryParse(points.Text,out pts)||pts<1||pts>9999)throw new IOException("Укажите от 1 до 9999 очков.");
    if(string.IsNullOrWhiteSpace(title.Text))throw new IOException("Введите название песни.");
    string file=path==""?"":z.File;
    if(path!=""&&path!=z.PathName()){
     Directory.CreateDirectory(Path.Combine(Store.Dir,"Music"));
     file=Guid.NewGuid().ToString("N")+Path.GetExtension(path).ToLowerInvariant();
     File.Copy(path,Path.Combine(Store.Dir,"Music",file));
    }
    var replacement=new Song{Title=title.Text.Trim(),Artist=artist.Text.Trim(),File=file,Length=l,Start=t,Points=pts};
    round.Songs[k]=replacement;
    try{db.Save();}catch{round.Songs[k]=z;throw;}
    Editor();
   }catch(Exception ex){MessageBox.Show(ex.Message);}
  };
  Btn("Сохранить",508,661,415,64,saveSong,true);
 }

}
