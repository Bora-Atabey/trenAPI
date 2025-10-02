using Microsoft.AspNetCore.Mvc;
using trenapi; 

namespace trenapi.Controllers
{
    [ApiController]
    [Route("api/rezervasyon")]
    public class RezervasyonController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] RezervasyonTalep talep)
        {
            if (talep is null || talep.Tren is null || talep.Tren.Vagonlar is null)
                return BadRequest(new { mesaj = "Geçersiz istek." });

            var sonuc = new RezervasyonSonuc();
            int kisi = talep.RezervasyonYapilacakKisiSayisi;

            if (!talep.KisilerFarkliVagonlaraYerlestirilebilir)
            {
                foreach (var v in talep.Tren.Vagonlar)
                {
                    int maks = (int)Math.Floor(v.Kapasite * 0.7);
                    if (v.DoluKoltukAdet + kisi <= maks)
                    {
                        sonuc.RezervasyonYapilabilir = true;
                        sonuc.YerlesimAyrinti.Add(new Yerlesim { VagonAdi = v.Ad, KisiSayisi = kisi });
                        return Ok(sonuc);
                    }
                }
                return Ok(sonuc);
            }

            int kalan = kisi;
            foreach (var v in talep.Tren.Vagonlar)
            {
                int maks = (int)Math.Floor(v.Kapasite * 0.7);
                int bos = maks - v.DoluKoltukAdet;
                if (bos <= 0) continue;

                int yerlestir = Math.Min(bos, kalan);
                if (yerlestir > 0)
                {
                    sonuc.YerlesimAyrinti.Add(new Yerlesim { VagonAdi = v.Ad, KisiSayisi = yerlestir });
                    kalan -= yerlestir;
                    if (kalan == 0) break;
                }
            }

            sonuc.RezervasyonYapilabilir = (kalan == 0);
            if (!sonuc.RezervasyonYapilabilir) sonuc.YerlesimAyrinti.Clear();
            return Ok(sonuc);
        }
    }
}
