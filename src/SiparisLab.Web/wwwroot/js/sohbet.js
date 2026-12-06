const pencere = document.getElementById("sohbet-pencere");
const mesajlar = document.getElementById("sohbet-mesajlar");
const form = document.getElementById("sohbet-form");
const girdi = document.getElementById("sohbet-girdi");
const gonder = form.querySelector("button");

document.getElementById("sohbet-dugme").addEventListener("click", () => {
    pencere.hidden = !pencere.hidden;
    if (!pencere.hidden) girdi.focus();
});

function balonEkle(metin, sinif) {
    const balon = document.createElement("div");
    balon.className = "sohbet-balon " + sinif;
    balon.textContent = metin; // innerHTML değil: gelen metin HTML olarak çalışmasın
    mesajlar.appendChild(balon);
    mesajlar.scrollTop = mesajlar.scrollHeight;
    return balon;
}

form.addEventListener("submit", async (olay) => {
    olay.preventDefault(); // sayfa yenilenmesin
    const mesaj = girdi.value.trim();
    if (!mesaj || gonder.disabled) return;

    balonEkle(mesaj, "sohbet-ben");
    girdi.value = "";
    gonder.disabled = true;
    const bekleyen = balonEkle("Yazıyor...", "sohbet-bot");

    try {
        const yanit = await fetch("/Sohbet/Sor", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": form.querySelector("[name=__RequestVerificationToken]").value
            },
            body: JSON.stringify({ mesaj })
        });
        const veri = await yanit.json();
        bekleyen.textContent = veri.cevap;
    } catch {
        bekleyen.textContent = "Cevap alınamadı. Sayfayı yenileyip tekrar dene.";
    } finally {
        gonder.disabled = false;
        girdi.focus();
    }
});

// Hafızam paneli: asistanın tuttuğu notları gösterir, tek tek ya da hepsini siler.
const hafizaPaneli = document.getElementById("sohbet-hafiza");
const notListesi = document.getElementById("sohbet-notlar");
const jeton = () => form.querySelector("[name=__RequestVerificationToken]").value;

async function notlariYukle() {
    notListesi.replaceChildren();
    const yanit = await fetch("/Sohbet/Notlar");
    if (!yanit.ok) {
        notListesi.textContent = "Hafıza şu an okunamadı.";
        return;
    }
    const notlar = await yanit.json();
    if (notlar.length === 0) {
        notListesi.textContent = "Henüz bir şey hatırlamıyorum.";
        return;
    }
    for (const not of notlar) {
        const satir = document.createElement("li");
        satir.className = "list-group-item d-flex justify-content-between align-items-start px-0";
        const metin = document.createElement("span");
        metin.textContent = not.metin; // innerHTML değil
        const sil = document.createElement("button");
        sil.type = "button";
        sil.className = "btn btn-sm btn-outline-danger ms-2";
        sil.textContent = "Sil";
        sil.addEventListener("click", async () => {
            await fetch("/Sohbet/NotSil?id=" + encodeURIComponent(not.id), { method: "POST", headers: { "RequestVerificationToken": jeton() } });
            notlariYukle();
        });
        satir.append(metin, sil);
        notListesi.appendChild(satir);
    }
}

document.getElementById("sohbet-hafiza-dugme").addEventListener("click", () => {
    hafizaPaneli.hidden = !hafizaPaneli.hidden;
    mesajlar.hidden = !hafizaPaneli.hidden;
    form.hidden = !hafizaPaneli.hidden;
    if (!hafizaPaneli.hidden) notlariYukle();
});

document.getElementById("sohbet-temizle").addEventListener("click", async () => {
    if (!confirm("Notların ve sohbet geçmişin silinsin mi?")) return;
    await fetch("/Sohbet/Temizle", { method: "POST", headers: { "RequestVerificationToken": jeton() } });
    mesajlar.replaceChildren();
    notlariYukle();
});
