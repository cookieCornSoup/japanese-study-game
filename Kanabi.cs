using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Input;
using System.Xml.Serialization;
using WPath=System.Windows.Shapes.Path;

public class Memory {
 public int level,tries,hits; public DateTime due;
}
public class Record {
 public Memory[] cards=Enumerable.Range(0,92).Select(i=>new Memory()).ToArray();
 public DateTime date; public int today,xp; public bool quiet,pet=true;
 public List<StudyAnswer> history=new List<StudyAnswer>();
}
partial class Kanabi:Window {
 const string hira="あいうえおかきくけこさしすせそたちつてとなにぬねのはひふへほまみむめもやゆよらりるれろわをん";
 const string kata="アイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワヲン";
 const string letters=hira+kata;
 string[] sounds="아 이 우 에 오 카 키 쿠 케 코 사 시 스 세 소 타 치 츠 테 토 나 니 누 네 노 하 히 후 헤 호 마 미 무 메 모 야 유 요 라 리 루 레 로 와 오 응".Split();
 string[] examples=(@"あめ/비 いぬ/개 うみ/바다 えき/역 おに/도깨비 かさ/우산 き/나무 くも/구름 けむり/연기 こえ/목소리
さくら/벚꽃 しお/소금 すし/초밥 せみ/매미 そら/하늘 たこ/문어 ちず/지도 つき/달 て/손 とり/새
なつ/여름 にく/고기 ぬの/천 ねこ/고양이 のり/김 はな/꽃 ひ/불 ふね/배 へや/방 ほし/별
まど/창문 みず/물 むし/벌레 め/눈 もも/복숭아 やま/산 ゆき/눈송이 よる/밤
らくだ/낙타 りす/다람쥐 るす/부재 れい/영 ろうそく/양초 わに/악어 みずをのむ/물을마시다 ほん/책
アイス/아이스크림 インク/잉크 ウサギ/토끼 エアコン/에어컨 オレンジ/오렌지 カメラ/카메라 キウイ/키위 クッキー/쿠키 ケーキ/케이크 コーヒー/커피
サラダ/샐러드 シャツ/셔츠 スープ/수프 セーター/스웨터 ソファ/소파 タクシー/택시 チーズ/치즈 ツナ/참치 テレビ/텔레비전 トマト/토마토
ナイフ/칼 ニュース/뉴스 ヌードル/면 ネクタイ/넥타이 ノート/공책 ハム/햄 ヒーロー/영웅 フォーク/포크 ヘルメット/헬멧 ホテル/호텔
マスク/마스크 ミルク/우유 ムース/무스 メロン/멜론 モデル/모델 ヤクルト/야쿠르트 ユニフォーム/유니폼 ヨーグルト/요구르트
ラジオ/라디오 リボン/리본 ルール/규칙 レモン/레몬 ロボット/로봇 ワイン/와인 ヲタク/오타쿠(속어) パン/빵").Split((char[])null,StringSplitOptions.RemoveEmptyEntries);
 Record data=new Record();
 static string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"study.xml");
 XmlSerializer xml=new XmlSerializer(typeof(Record));
 Random rng=new Random();
 StackPanel panel; Window buddy;
 Action enter; Action<int> choose;
 int known {get{return data.cards.Count(m=>m.tries>0);}}
 string Sound(int i){return sounds[i%46];}
 Brush B(string s){return (Brush)new BrushConverter().ConvertFromString("#"+s);}
 TextBlock T(string s,double size=16,string color="353352"){
 return new TextBlock{Text=s,FontSize=size,Foreground=B(color),TextAlignment=TextAlignment.Center,Margin=new Thickness(2,5,2,5),FontWeight=FontWeights.SemiBold};}
 StackPanel Row(){var r=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};panel.Children.Add(r);return r;}
 Button Btn(Panel p,string label,Action a,bool main=false,double width=180,int size=16){
 var b=new Button{Content=label,FontSize=size,Width=width,Height=size>25?94:50,Background=B(main?"604AC3":"FFFFFF"),Foreground=B(main?"FFFFFF":"433C69"),BorderThickness=new Thickness(0),Cursor=Cursors.Hand,Focusable=false,Margin=new Thickness(5),FontWeight=FontWeights.Bold};
 var border=new FrameworkElementFactory(typeof(Border));
 border.SetValue(Border.CornerRadiusProperty,new CornerRadius(15));
 border.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Control.BackgroundProperty));
 var content=new FrameworkElementFactory(typeof(ContentPresenter));
 content.SetValue(HorizontalAlignmentProperty,HorizontalAlignment.Center);content.SetValue(VerticalAlignmentProperty,VerticalAlignment.Center);
 border.AppendChild(content); b.Template=new ControlTemplate(typeof(Button)){VisualTree=border};
 b.MouseEnter+=(s,e)=>b.Opacity=.78;b.MouseLeave+=(s,e)=>b.Opacity=1;
 b.Click+=(s,e)=>a();p.Children.Add(b);return b;}
 void Float(UIElement item,int distance){
 if(data.quiet)return;
 var tr=new TranslateTransform(); item.RenderTransform=tr;
 tr.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(0,distance,TimeSpan.FromSeconds(1.6)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever});}
 void Draw(Canvas c,string path,string color){c.Children.Add(new WPath{Data=Geometry.Parse(path),Fill=B(color)});}
 Canvas Cat(){
 var c=new Canvas{Width=100,Height=100};
 Draw(c,"M10,53 L12,9 Q13,4 36,23 Q50,19 64,23 Q88,4 88,9 L90,53 C99,105 1,105 10,53","493A62");
 Draw(c,"M17,49 L18,21 34,32 Q50,27 66,32 L82,21 83,49 C96,96 4,96 17,49","FFF3DE");
 Draw(c,"M20,40 L20,24 33,33 Q31,44 20,40 M67,33 L80,24 80,40 Q69,44 67,33","FFAC88");
 Draw(c,"M30,49 h6 v10 h-6z M64,49 h6 v10 h-6z M46,59 L54,59 50,64z M50,63 Q45,70 41,64 Q44,73 50,67 Q57,73 59,64 Q55,70 50,63","423050");
 Draw(c,"M21,62 h12 v5 h-12z M67,62 h12 v5 h-12z","FFAFB0");Float(c,-5);return c;}
 Canvas Village(){
 var c=new Canvas{Width=760,Height=220,ClipToBounds=true,Background=new LinearGradientBrush((Color)ColorConverter.ConvertFromString("#A396E4"),(Color)ColorConverter.ConvertFromString("#FFD1AC"),90)};
 Draw(c,"M550,89 A42,42 0 1 1 634,89 A42,42 0 1 1 550,89","FFF2C7");
 Draw(c,"M0,172 L130,93 208,134 345,32 538,159 674,95 760,141 V220 H0Z","918AC5");
 Draw(c,"M273,86 L345,32 425,85 368,67 353,81 330,62Z","FFF2ED");
 Draw(c,"M0,155 Q140,95 357,170 Q610,111 760,145 V220 H0Z","5D638F");
 Draw(c,"M0,184 Q420,142 760,187 V220 H0Z","42496F");
 int count=1+new[]{5,10,20,46,92}.Count(n=>known>=n);
 for(int i=0;i<count;i++){
 var h=new Canvas(); Canvas.SetLeft(h,new[]{145,526,238,610,55,451}[i]);Canvas.SetTop(h,120+(i%3)*9);c.Children.Add(h);
 Draw(h,"M0,18 H64 V62 H0Z","F3B4A1");Draw(h,"M-9,21 L6,-4 H58 L73,21Z","443858");Draw(h,"M8,30 H26 V48 H8Z M39,30 H55 V62 H39Z","FFE798");}
 Draw(c,"M0,0 H175 Q170,42 122,36 Q111,65 70,58 Q38,95 0,90Z M760,0 H621 Q630,33 668,32 Q692,70 760,65Z","F6ACC7");
 for(int i=0;i<16;i++){var f=T("❀",13,"FFF1EE");Canvas.SetLeft(f,(i*137)%745);Canvas.SetTop(f,(i*53)%138);c.Children.Add(f);Float(f,10+i);}
 var cat=Cat();Canvas.SetLeft(cat,330);Canvas.SetTop(cat,113);c.Children.Add(cat);return c;}
 void Page(){
 StopRecording(); StopAudio(); audioStatus=null;
 enter=null;choose=null;
 panel=new StackPanel{Width=760,Height=650,Background=B("F5F2FC")};
 Content=new Viewbox{Child=panel};
 var r=Row();Btn(r,"K A N A B I    /    마을",Home,false,210);Btn(r,"글자 도감",()=>Book(0),false,140);
 Btn(r,"달력",()=>StudyCalendar(DateTime.Today),false,86);
 Btn(r,"설정",Settings,false,86);r.Children.Add(T("   Lv. "+(1+data.xp/50)+"    ·    "+data.xp+" XP",17,"7052BB")); }
 void Day(){if(data.date!=DateTime.Today){data.today=0;data.date=DateTime.Today;}}
 void Home(){
 Day();Page();panel.Children.Add(Village());
 panel.Children.Add(T(data.today>=3?"오늘 목표 달성!   더 놀다 갈까?":"오늘은 세 글자만 같이 해볼까?",25));
 panel.Children.Add(T("오늘 정답 "+data.today+" / 3     ·     풀어 본 글자 "+known+" / 92     ·     복습할 글자 "+Due().Count(),16,"72668F"));
 var bar=new ProgressBar{Width=476,Height=8,Maximum=92,Value=known,Foreground=B("8869D6"),Background=B("E2DAF5"),Margin=new Thickness(10)};panel.Children.Add(bar);
 int next=new[]{5,10,20,46,92}.FirstOrDefault(n=>n>known);
 panel.Children.Add(T(next==0?"마을 완성  ·  모든 집이 열렸어요":"다음 집까지 "+(next-known)+"글자",14));
 enter=()=>Start(3,-1);Btn(Row(),"▶    3문제 시작하기     Enter",enter,true,390,18);
 var r=Row();Btn(r,"30초 복습",()=>Start(3,2),false,135);Btn(r,"히라가나 +5",()=>Start(5,0),false,145);Btn(r,"가타카나 +5",()=>Start(5,1),false,145);Btn(r,"혼합 10문제",()=>Start(10,-1),false,145);
 panel.Children.Add(T("잠시 자리를 비울 땐 창을 최소화하세요. 고양이를 누르면 돌아와요.",14,"736F8D"));}
 IEnumerable<int> Due(){return Enumerable.Range(0,92).Where(i=>data.cards[i].tries>0&&data.cards[i].due<=DateTime.Now).OrderBy(i=>data.cards[i].due);}
 void Book(int k){Page();var row=Row();Btn(row,"히라가나",()=>Book(0),k==0);Btn(row,"가타카나",()=>Book(1),k==1);
 panel.Children.Add(T("글자를 눌러 발음과 단어를 확인하세요   ·   보라색은 풀어 본 글자",15));
 for(int j=0;j<6;j++){var r=Row();for(int n=j*8;n<Math.Min(46,j*8+8);n++){int i=n+46*k;Btn(r,letters[i]+"  "+Sound(i),()=>Card(i,true),data.cards[i].tries>0,80,18);}}
 panel.Children.Add(T("を · ヲ는 보통 ‘오’로 읽어요.  ん · ン은 뒤따르는 소리에 따라 달라져요.",14));}
 Queue<int> queue=new Queue<int>();int total,score,mode;
 void Start(int count,int kind){
 mode=kind;var all=Enumerable.Range(0,92);var seen=all.Where(i=>data.cards[i].tries>0);
 var fresh=all.Where(i=>data.cards[i].tries==0&&(kind<0||i/46==kind));
 IEnumerable<int> picks;
 if(kind==2)picks=Due().Concat(seen.OrderBy(i=>data.cards[i].level)).Distinct();
 else if(kind<0)picks=Due().Take(count==3?2:6).Concat(fresh).Concat(Due()).Concat(seen.OrderBy(i=>rng.Next())).Distinct();
 else picks=fresh.Concat(seen.Where(i=>i/46==kind).OrderBy(i=>data.cards[i].due));
 queue=new Queue<int>(picks.Take(count));total=queue.Count;score=0;
 if(total==0){MessageBox.Show("먼저 한 문제를 풀면 복습할 수 있어요.");return;}Next();}
 void Next(){
 if(queue.Count==0){Page();panel.Children.Add(Village());panel.Children.Add(T("수고했어!   "+total+"문제 중 "+score+"개 정답",26));
 panel.Children.Add(T("오늘 정답 "+data.today+"개   ·   오늘도 한 걸음!"));
 enter=()=>Start(3,mode);Btn(Row(),"3문제 더   ↵",enter,true);Btn(Row(),"오늘은 여기까지",Home);return;}
 int i=queue.Dequeue();if(data.cards[i].tries==0)Card(i,false);else Quiz(i);}
 void Card(int i,bool book,Action back=null){
 Page();var m=data.cards[i];string[] ex=examples[i].Split('/');
 panel.Children.Add(T((i<46?"히라가나":"가타카나")+"    /    "+(book?"정답 "+m.hits+" · 시도 "+m.tries:"새 글자"),17,"8056AD"));
 var glyph=T(letters[i].ToString(),114);panel.Children.Add(glyph);Float(glyph,-6);
 panel.Children.Add(T(Sound(i),28));panel.Children.Add(T(ex[0]+"    ·    "+ex[1],25,"7551AC"));
 AddVoiceControls(i);
 enter=()=>{if(back!=null)back();else if(book)Book(i/46);else Quiz(i);};Btn(Row(),back!=null?"기록으로":book?"도감으로":"기억했어!   ↵",enter,true,280);}
 int[] Options(int i){
 var list=new List<int>{i};
 foreach(int j in Enumerable.Range(i/46*46,46).OrderBy(x=>rng.Next())){
 if(j!=i&&list.All(x=>Sound(x)!=Sound(j)))list.Add(j);if(list.Count==3)break;}
 return list.OrderBy(x=>rng.Next()).ToArray();}
 void Quiz(int i){
 Page();bool reverse=data.cards[i].tries%2==1;
 bool listening=!reverse&&data.cards[i].tries>0;
 panel.Children.Add(T((total-queue.Count)+" / "+total+"     ·     "+(listening?"들리는 글자를 골라 보세요":reverse?"이 글자의 소리는?":"이 소리에 맞는 글자는?"),21));
 panel.Children.Add(Cat());
 if(listening) AddListeningPrompt(i);
 else panel.Children.Add(T(reverse?letters[i].ToString():Sound(i),75));
 var r=Row();var opts=Options(i);
 choose=n=>{choose=null;Answer(i,opts[n]);};
 for(int n=0;n<3;n++){int k=n;Btn(r,reverse?Sound(opts[n]):letters[opts[n]].ToString(),()=>{if(choose!=null)choose(k);},false,150,40);}
 panel.Children.Add(T("숫자 키   1    2    3",16,"85739F"));}
 void Grade(int i,bool ok){
 Day();var m=data.cards[i];m.tries++;
 data.history.Add(new StudyAnswer{Date=DateTime.Today,Card=i,Correct=ok});
 if(ok){m.hits++;data.today++;data.xp+=5;if(m.due<=DateTime.Now){m.level=Math.Min(5,m.level+1);m.due=DateTime.Now.AddDays(new[]{0,1,3,7,14,30}[m.level]);}}
 else{m.level=0;m.due=DateTime.Now.AddMinutes(3);}}
 void Answer(int i,int picked){
 bool ok=i==picked;Grade(i,ok);if(ok)score++;else if(total<15){queue.Enqueue(i);total++;}
 Save();Page();panel.Children.Add(Cat());panel.Children.Add(T(ok?"맞았어!    +5 XP":"다시 기억해 볼까?",27,"8056AD"));
 panel.Children.Add(T(letters[i]+"   "+Sound(i),58));
 panel.Children.Add(T(examples[i].Replace("/","   ·   "),24));
 if(!ok)panel.Children.Add(T("선택한 답   "+letters[picked]+" = "+Sound(picked)));
 enter=Next;Btn(Row(),queue.Count==0?"결과 보기   ↵":"다음   ↵",Next,true,250);}
 void Settings(){Page();panel.Children.Add(T("학습 환경",27));Btn(Row(),"움직임   "+(data.quiet?"꺼짐":"켜짐"),()=>{data.quiet=!data.quiet;Save();Settings();});
 Btn(Row(),"최소화 시 고양이   "+(data.pet?"켜짐":"꺼짐"),()=>{data.pet=!data.pet;Save();Settings();},false,270);
 panel.Children.Add(T("정답을 맞힌 글자는 1 · 3 · 7 · 14 · 30일 간격으로 복습해요.\n틀린 글자는 3분 뒤 복습 목록에 다시 들어와요.\n\nEnter  진행     /     1~3  답 선택     /     Esc  마을로\n\n기록은 실행 파일 옆 study.xml에 저장해요.\n일본어 음성  VOICEVOX:ずんだもん",16));Btn(Row(),"마을로",Home,true);}
 void Save(){try{using(var stream=File.Create(file+".tmp"))xml.Serialize(stream,data);if(File.Exists(file))File.Replace(file+".tmp",file,file+".bak");else File.Move(file+".tmp",file);}
 catch(Exception e){MessageBox.Show("저장 실패  "+e.Message);}}
 void Mini(){
 if(!data.pet||buddy!=null)return;
 var area=SystemParameters.WorkArea;
 buddy=new Window{Title="카나비",Width=104,Height=105,Left=area.Right-130,Top=area.Bottom-132,WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,Topmost=true,ShowInTaskbar=false,Content=Cat(),Cursor=Cursors.Hand,ToolTip="클릭하면 이어서 공부해요. 우클릭하면 숨겨요."};
 buddy.MouseLeftButtonUp+=(s,e)=>{WindowState=WindowState.Normal;Activate();};buddy.MouseRightButtonUp+=(s,e)=>buddy.Close();buddy.Closed+=(s,e)=>buddy=null;buddy.Show();}
 Kanabi(bool test){
 Title="카나비   ·   KANABI";Width=800;Height=720;MinWidth=490;MinHeight=450;WindowStartupLocation=WindowStartupLocation.CenterScreen;Background=B("F5F2FC");FontFamily=new FontFamily("Malgun Gothic");
 if(!test&&File.Exists(file))using(var f=File.OpenRead(file))data=(Record)xml.Deserialize(f);
 PreviewKeyDown+=(s,e)=>{if(e.IsRepeat)return;if(e.Key==Key.Escape)Home();else if(e.Key==Key.Enter&&enter!=null)enter();else if(choose!=null&&e.Key>=Key.D1&&e.Key<=Key.D3)choose(e.Key-Key.D1);};
 StateChanged+=(s,e)=>{if(WindowState==WindowState.Minimized){StopAudio();Mini();}else if(buddy!=null)buddy.Close();};
 Closed+=(s,e)=>{if(buddy!=null)buddy.Close(); StopRecording(); StopAudio(); if(audio!=null)audio.Dispose();};Home();}
 [STAThread]static int Main(string[] args){
 bool test=args.Contains("--test");
 try{var app=new Application();var w=new Kanabi(test);
 if(test){
 file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".xml"); w.Start(3,-1);w.enter();w.Answer(0,1);w.enter();w.enter();w.Answer(1,1);w.Next();w.Answer(2,2);w.Next();w.Answer(0,0);w.Next();using(var f=File.OpenRead(file)){var d=(Record)w.xml.Deserialize(f); if(d.today!=3||d.cards[0].tries!=2||w.queue.Count!=0)throw new Exception("session");} File.Delete(file);File.Delete(file+".bak"); w.data=new Record();
 if(w.examples.Length!=92||w.sounds.Length!=46)throw new Exception("count");
 for(int i=0;i<92;i++){
  foreach(bool word in new[]{false,true})
   using(var clip=w.OpenClip(i,word))
    if(clip.ReadByte()!=82||clip.ReadByte()!=73||clip.ReadByte()!=70||clip.ReadByte()!=70)throw new Exception("wave");
 }
 if(!w.MatchesWord(23,"猫。")||!w.MatchesWord(23,"ネコ")||w.MatchesWord(23,"犬"))throw new Exception("word comparison");
 w.Grade(0,true);w.Grade(1,false);w.Grade(0,false);
 var history=w.AnswersOn(DateTime.Today);
 if(history.Length!=3||history.Count(entry=>entry.Correct)!=1)throw new Exception("history");
 w.StudyCalendar(DateTime.Today);w.StudyDay(DateTime.Today);w.ReviewDay(history);
 if(w.total!=2)throw new Exception("history review");
 w.data=new Record();
 for(int i=0;i<92;i++){if(!w.examples[i].Split('/')[0].Contains(letters[i]))throw new Exception("word "+i);w.Options(i);w.Grade(i,true);}
 w.Book(1);w.Start(3,2);w.Home();w.Measure(new Size(800,720));w.Arrange(new Rect(0,0,800,720));w.UpdateLayout();
 using(var stream=new MemoryStream()){w.xml.Serialize(stream,w.data);stream.Position=0;var saved=(Record)w.xml.Deserialize(stream);if(saved.cards[91].hits!=1||saved.history.Count!=92)throw new Exception("save");}
 return 0;}
 return app.Run(w);}
 catch(Exception e){if(test)Console.Error.WriteLine(e);else MessageBox.Show(e.Message);return 1;}}
}

