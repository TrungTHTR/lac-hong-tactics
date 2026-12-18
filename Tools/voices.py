"""Generate original selection lines locally with eSpeak NG 0.2.4 loader.
No voice model, library binary or online service is required by the game.
"""
from pathlib import Path
import ctypes as c
import espeakng_loader as es
import numpy as np
import soundfile as sf
from scipy.signal import butter, sosfilt, resample_poly
import hashlib, unicodedata, sys

# Nation order matches the roster. Rotate distinct, short responses by role.
scripts=[
("vi", "Tư lệnh|Sở chỉ huy|Bộ binh|Dân quân|Công binh|Xe tăng|Pháo binh|Phòng không|Tên lửa|Không quân|Hải quân",
"Sẵn sàng|Rõ lệnh|Có mặt|Đang nghe|Đã rõ|Xin nhận lệnh|Chờ lệnh|Đã vào vị trí|Vâng, thưa chỉ huy"),
("en-us","Command|Headquarters|Infantry|Militia|Engineers|Armor|Artillery|Air guard|Missile team|Air wing|Fleet",
"Ready|Standing by|Reporting in|On station|All set|We hear you|Awaiting orders|With you|Here, commander"),
("ru","Командир|Штаб|Пехота|Ополчение|Инженеры|Танки|Артиллерия|Воздушная охрана|Ракетный отряд|Авиация|Флот",
"На связи|Всё готово|Ждём приказа|Вас слышно|На месте|Есть|Поняли|Готовы|Слушаю"),
("en","Commander|Headquarters|Infantry|Home guard|Engineers|Armour|Artillery|Air defence|Missile section|Air force|Navy",
"At your service|Ready here|Standing by|Loud and clear|Awaiting your word|Present|Understood|Very good|Ready, sir"),
("de","Kommandant|Hauptquartier|Infanterie|Miliz|Pioniere|Panzer|Artillerie|Luftwache|Raketenstaffel|Luftwaffe|Marine",
"Bereit|Verstanden|Zur Stelle|Wir hören|Alles klar|Warten auf Befehle|In Position|Zu Diensten|Wir sind da"),
("fr","Commandant|Quartier général|Infanterie|Milice|Génie|Blindés|Artillerie|Défense aérienne|Unité de missiles|Aviation|Marine",
"À vos ordres|En place|Bien reçu|On écoute|Présent|Tout est prêt|En attente|Compris|On est là"),
("cmn","指挥官|指挥部|步兵|民兵|工兵|坦克|炮兵|防空队|导弹队|空军|海军",
"准备好了|收到|请指示|明白|就位|正在待命|到|听到了|随时出发"),
("ja","しれいかん|しれいぶ|ほへい|みんぺい|こうへい|せんしゃ|ほうへい|ぼうくうたい|ミサイルたい|くうぐん|かいぐん",
"じゅんびかんりょう|りょうかい|たいきちゅう|はい|きこえます|いけます|おまかせください|ここにいます|しじをどうぞ"),
("ko","사령관|사령부|보병|민병대|공병|전차|포병|방공대|미사일 부대|공군|해군",
"준비 완료|알겠습니다|대기 중입니다|보고합니다|네|잘 들립니다|확인했습니다|여기 있습니다|명령을 기다립니다"),
("hi","सेनापति|मुख्यालय|पैदल सेना|जन सेना|इंजीनियर|टैंक दल|तोपखाना|वायु रक्षा|मिसाइल दल|वायु सेना|नौसेना",
"तैयार हैं|जी हाँ|समझ गए|आदेश दें|मौजूद हैं|सुन रहे हैं|सब तैयार|जी श्रीमान|हम यहाँ हैं"),
("he","מְפַקֵּד|מִפְקָדָה|חֵיל רַגְלִים|מִשְׁמָר|הַנְדָּסָה|שִׁרְיוֹן|תּוֹתְחָנִים|הֲגָנָה אֲוִירִית|יְחִידַת טִילִים|חֵיל הָאֲוִיר|חֵיל הַיָּם",
"מוּכָנִים|קִבַּלְנוּ|אֲנַחְנוּ כָּאן|מַקְשִׁיבִים|בְּסֵדֶר|מַמְתִּינִים|מְאַשְּׁרִים|כֵּן|הַכֹּל מוּכָן")]
vietnam = [
    "Anh em, theo tôi!|Tôi nghe đây. Báo cáo đi!|Vững tâm nào, có tôi đây!",
    "Sở chỉ huy nghe rõ!|Đã nhận tin. Cảm ơn đồng chí!|Cả đội đang chờ lệnh!",
    "Bộ binh có mặt!|Anh em mình cùng tiến nào!|Rõ rồi, đi thôi!",
    "Dân quân sẵn sàng!|Làng mình, mình giữ!|Có chúng tôi đây!",
    "Công binh đến rồi!|Để chúng tôi lo!|Cùng nhau qua sông nào!",
    "Kíp xe đã đủ!|Xe tăng sẵn sàng!|Máy đã nổ, đi thôi!",
    "Pháo binh nghe rõ!|Cả đội vào vị trí rồi!|Chờ lệnh đồng chí!",
    "Phòng không có mặt!|Bầu trời này, có chúng tôi!|Chúng tôi vẫn đang theo dõi!",
    "Đơn vị tên lửa báo cáo!|Đã rõ, thưa chỉ huy!|Tất cả sẵn sàng rồi!",
    "Phi đội nghe rõ!|Bầu trời gọi rồi, anh em!|Cất cánh thôi!",
    "Hải quân xin nghe!|Vững tay lái nhé, anh em!|Cùng ra khơi nào!"
]
rally = ["", "Let's go!", "Вперёд!", "Let's move!", "Auf geht's!", "En avant !",
         "出发！", "いくぞ！", "가자!", "चलो!", "קדימה!"]
# Separate recordings for primary and reserve orders. The role selects voice pitch.
rallies={
  0: ((4,"Gia cố ngay! Giữ vững tuyến đường!"),(2,"Bám chắc vị trí!")),
  1: ((9,"Flight window open. Let's fly!"),(2,"Scouts, eyes forward!")),
  2: ((5,"Танки, вперёд!"),(6,"Орудия на позицию!")),
  4: ((4,"Stellung verstärken!"),(7,"Stellung halten!")),
  3: ((10,"Full speed ahead!"),(7,"Eyes on the coast!")),
  5: ((6,"Feu sur la muraille !"),(4,"Dégagez le passage !")),
  6: ((2,"全队渡河！"),(4,"工兵开路！")),
  8: ((8,"목표 확인! 발사!"),(6,"포병대, 경계 개시!")),
  9: ((3,"पहाड़ी से आगे बढ़ो!"),(5,"खाई से बाहर निकलो!")),
  10: ((8,"המטרה זוהתה, אש!"),(6,"פרצו את הביצור!")),
  7: ((3,"じょうりく、かいし！"),(2,"ぜんいん、こうしゃ！"))
}
def lines():
    if "--doctrine" in sys.argv:
        for n,orders in rallies.items():
            if "--new" in sys.argv and n in (0,1,2,4,7):continue
            for i,(k,text) in enumerate(orders,1):
                yield n,k,i,scripts[n][0],text
        return
    for n,(lang,names,replies) in enumerate(scripts):
        phrases=replies.split('|')
        for k,role in enumerate(names.split('|')):
            for i in range(3):
                reply=phrases[(k*2+i*3)%len(phrases)]
                text=[role+", "+reply+"!", reply+"! "+role+".", role+"! "+rally[n]][i]
                yield n,k,i,lang,vietnam[k].split("|")[i] if n==0 else text
def main():
    lib=es.load_library()
    sr=lib.espeak_Initialize(2,0,es.get_data_path().encode(),0)
    assert sr==22050
    chunks=[]
    @c.CFUNCTYPE(c.c_int,c.POINTER(c.c_short),c.c_int,c.c_void_p)
    def callback(wav,size,event):
        if wav and size: chunks.append(np.ctypeslib.as_array(wav,(size,)).copy())
        return 0
    lib.espeak_SetSynthCallback(callback)
    out=Path(__file__).resolve().parents[1]/"Web/voices"
    out.mkdir(exist_ok=True)
    seen=set()
    for n,k,i,lang,text in lines():
        if lang=="he": text="".join(ch for ch in text if not unicodedata.combining(ch))
        if "--he" in sys.argv and lang!="he": continue
        assert lib.espeak_SetVoiceByName(lang.encode())==0,lang
        lib.espeak_SetParameter(1,[166,177,183][i]+(k%3)*3,0)
        lib.espeak_SetParameter(3,[29,48,42,56,38,31,40,50,35,49,33][k]+i*2,0)
        lib.espeak_SetParameter(4,[53,62,68][i],0)
        chunks.clear()
        data=text.encode("utf8")
        assert lib.espeak_Synth(data,len(data)+1,0,1,0,1,None,None)==0
        a=np.concatenate(chunks).astype(float)/32768
        loud=np.where(abs(a)>.006)[0]
        assert len(loud)>500,(text,len(loud))
        a=a[max(0,loud[0]-220):loud[-1]+700]
        # Preserve consonants and low mids. Gentle dynamic compression, no radio
        # saturation or delayed copy. Leave headroom for the decoded Ogg peaks.
        from scipy.ndimage import uniform_filter1d, maximum_filter1d
        a=sosfilt(butter(2,85,fs=sr,btype="highpass",output="sos"),a)
        envelope=np.sqrt(np.maximum(uniform_filter1d(a*a,900),1e-7))
        a/=np.maximum(envelope,.035)**.53
        a*=.208/np.std(a)
        peaks=maximum_filter1d(abs(a),441)
        a/=uniform_filter1d(np.maximum(1,peaks/.80),321)
        # Gentle soft knee on occasional transients, normalized speech level.
        a *= .235/np.std(a)
        a = np.sign(a)*(.55+np.tanh(np.maximum(abs(a)-.55,0)/.23)*.23-np.maximum(.55-abs(a),0))
        a[:110]*=np.linspace(0,1,110)
        a[-220:]*=np.linspace(1,0,220)
        assert .4<len(a)/sr<6,(n,k,i,text,len(a)/sr)
        sig=hashlib.md5(a.tobytes()).digest()
        assert sig not in seen,text
        seen.add(sig)
        filename=f"order-{n}-{i}.ogg" if "--doctrine" in sys.argv else f"{n}-{k}-{i}.ogg"
        sf.write(out/filename,a,sr,subtype="VORBIS",compression_level=.32)
        # Check the decoded signal. Vorbis can overshoot the pre-encode limiter.
        if "--doctrine" in sys.argv:
            for _ in range(4):
                peak=np.max(np.abs(sf.read(out/filename)[0]))
                if peak<=.94: break
                a*=.84/peak
                sf.write(out/filename,a,sr,subtype="VORBIS",compression_level=.32)
            assert np.max(np.abs(sf.read(out/filename)[0]))<=.94,filename
        if k==10 and i==2: print(lang,len(seen),round(len(a)/sr,2),flush=True)
    assert len(seen)==((12 if "--new" in sys.argv else 22) if "--doctrine" in sys.argv else 33 if "--he" in sys.argv else 363)
if __name__=="__main__":main()
