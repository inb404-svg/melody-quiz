using System;
using System.IO;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Linq;
using System.Text;
using System.Reflection;

public class Song {
 public string Artist="",Title="",File="";
 public int Points;
 public double Start,Length=15;
 public string PathName(){return Path.Combine(Store.Dir,"Music",Path.GetFileName(File));}
 public bool Ready(){return File!="" && System.IO.File.Exists(PathName());}
}
public class Round {
 public string Name;
 public string[] Names={"Категория 1","Категория 2","Категория 3","Категория 4"};
 public Song[] Songs=new Song[16];
 public List<int> Done=new List<int>();
 public Round(){for(int i=0;i<16;i++)Songs[i]=new Song{Points=50*(1+(i+i/4)%4)};}
}
public class Store {
 public static string Dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Data");
 public List<Round> Rounds=new List<Round>();
 public int Theme=0;
 public int Current;
 public double Volume=.75,Interval=.75,Limit=15;
 public static JavaScriptSerializer Json=new JavaScriptSerializer();
 static string FileName {get{return Path.Combine(Dir,"game.json");}}
 public void Save(){
  Directory.CreateDirectory(Path.Combine(Dir,"Music"));
  string temp=FileName+".new";
  File.WriteAllText(temp,Json.Serialize(this),Encoding.UTF8);
  if(File.Exists(FileName))File.Replace(temp,FileName,FileName+".bak");
  else File.Move(temp,FileName);
 }
 public static Store Load(){
  if(File.Exists(FileName))return Json.Deserialize<Store>(File.ReadAllText(FileName));
  Store s=new Store();Round r=null;int row=0;
  using(var rd=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("seed"))){
   string line;
   while((line=rd.ReadLine())!=null){
    if(line.StartsWith("## Тур ")){r=new Round{Name=line.Split('·')[1].Trim()};s.Rounds.Add(r);row=0;}
    if(line.StartsWith("| **")){
     var fields=line.Replace("**","").Split('|');
     r.Names[row]=fields[1].Trim();
     for(int j=0;j<4;j++){
      var parts=fields[2+j].Trim().Split(new[]{"<br>"},StringSplitOptions.None);
      var song=r.Songs[row*4+j];song.Artist=parts[0];song.Title=parts[1];
     }
     row++;
    }
   }
  }
  s.Save();return s;
 }
}
