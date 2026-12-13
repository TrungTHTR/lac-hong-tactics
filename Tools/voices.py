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
def lines():
    for n,(lang,names,replies) in enumerate(scripts):
        phrases=replies.split('|')
        for k,role in enumerate(names.split('|')):
            for i in range(3):
                yield n,k,i,lang,role+", "+phrases[(k*2+i*3)%len(phrases)]+"."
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
        lib.espeak_SetParameter(1,158+5*i+3*(k%4),0)
        lib.espeak_SetParameter(3,[29,48,42,56,38,31,40,50,35,49,33][k]+i*2,0)
        chunks.clear()
        data=text.encode("utf8")
        assert lib.espeak_Synth(data,len(data)+1,0,1,0,1,None,None)==0
        a=np.concatenate(chunks).astype(float)/32768
        loud=np.where(abs(a)>.006)[0]
        assert len(loud)>500,(text,len(loud))
        a=a[max(0,loud[0]-220):loud[-1]+700]
        # Band-limited radio sound and a quiet, short room reflection.
        a=sosfilt(butter(2,[170,4350],fs=sr,btype="bandpass",output="sos"),a)
        a=np.tanh(2.2*a)
        a[819:]+=.115*a[:-819]
        a*=min(.89/np.max(abs(a)),.17/np.std(a))
        assert .4<len(a)/sr<6,(n,k,i,text,len(a)/sr)
        sig=hashlib.md5(a.tobytes()).digest()
        assert sig not in seen,text
        seen.add(sig)
        sf.write(out/f"{n}-{k}-{i}.ogg",resample_poly(a,320,441),16000,subtype="VORBIS")
        if k==10 and i==2: print(lang,len(seen),round(len(a)/sr,2),flush=True)
    assert len(seen)==(33 if "--he" in sys.argv else 363)
if __name__=="__main__":main()
