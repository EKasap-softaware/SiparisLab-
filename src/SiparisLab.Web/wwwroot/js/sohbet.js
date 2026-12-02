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
