# Visual Guide - PKI Lab Exercise 4

## 🎯 Цел на Вежбата

Да се создаде целосна PKI (Public Key Infrastructure) хиерархија за безбедна комуникација.

---

## 📊 PKI Хиерархија (100 Поени)

```
┌─────────────────────────────────────┐
│      FINKI Root CA                  │
│      (Самопотпишан)                 │
│      🔑 4096 бита                   │
│      ⏱️  10 години                   │
└──────────────┬──────────────────────┘
               │ потпишува
               ↓
┌─────────────────────────────────────┐
│      IB Intermediate CA             │
│      (Потпишан од FINKI CA)         │
│      🔑 2048 бита                   │
│      ⏱️  5 години                    │
└──────────────┬──────────────────────┘
               │ потпишува
               ↓
┌─────────────────────────────────────┐
│      Lab CA                         │
│      (Потпишан од IB CA)            │
│      🔑 2048 бита                   │
│      ⏱️  3 години                    │
└──────────────┬──────────────────────┘
               │ потпишува
        ┌──────┴──────┐
        ↓             ↓
┌──────────────┐ ┌──────────────┐
│   Server     │ │   Client     │
│ Certificate  │ │ Certificate  │
│              │ │              │
│ localhost    │ │ studentX@... │
│ 🔑 2048 бита │ │ 🔑 2048 бита │
│ ⏱️  1 година  │ │ ⏱️  1 година  │
└──────────────┘ └──────────────┘
     (HTTPS)         (Browser)
```

---

## 📊 Поедноставена PKI (50 Поени)

```
┌─────────────────────────────────────┐
│      FINKI Root CA                  │
│      (Самопотпишан)                 │
│      🔑 4096 бита                   │
└──────────────┬──────────────────────┘
               │ потпишува
               ↓
┌─────────────────────────────────────┐
│      IB Intermediate CA             │
│      (Потпишан од FINKI CA)         │
│      🔑 2048 бита                   │
└──────────────┬──────────────────────┘
               │ потпишува
        ┌──────┴──────┐
        ↓             ↓
┌──────────────┐ ┌──────────────┐
│   Server     │ │   Client     │
│ Certificate  │ │ Certificate  │
└──────────────┘ └──────────────┘
```

---

## 🚀 Чекори за Извршување (100 Поени)

### Чекор 1: Генерирање на Сертификати
```bash
./setup-pki.sh
```

**Излез:**
```
[1/7] Creating directory structure... ✓
[2/7] Generating FINKI Root CA... ✓
[3/7] Generating IB Intermediate CA... ✓
[4/7] Generating Lab CA... ✓
[5/7] Generating Server Certificate... ✓
[6/7] Generating Client Certificate... ✓
[7/7] Verifying certificate chain... ✓
```

### Чекор 2: Верификација
```bash
./verify-pki.sh
```

**Излез:**
```
[1/6] Checking FINKI Root CA... ✓
[2/6] Checking IB Intermediate CA... ✓
[3/6] Checking Lab CA... ✓
[4/6] Checking Server Certificate... ✓
[5/6] Checking Client Certificate(s)... ✓
[6/6] Checking Certificate Chain Integrity... ✓
```

### Чекор 3: HTTPS Конфигурација
```bash
./configure-dotnet-https.sh
```

**Излез:**
```
[1/3] Converting certificates for .NET... ✓
[2/3] Updating appsettings.json... ✓
[3/3] Trust the Root CA certificate... ✓
```

### Чекор 4: Trust Root CA
```bash
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki/finki-ca/certs/finki-ca.cert.pem
```

### Чекор 5: Стартувај Апликација
```bash
dotnet run
```

**Излез:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

### Чекор 6: Тестирај HTTPS
```bash
./test-https.sh
```

или

```bash
curl --cacert pki/finki-ca/certs/finki-ca.cert.pem https://localhost:5001
```

### Чекор 7: Инсталирај Client Certificate

#### Chrome/Edge:
1. Settings → Security → Manage Certificates
2. Import → `pki/certs/client-[ИНДЕКС].p12`
3. Password: твојот индекс

#### Firefox:
1. Settings → Privacy & Security → Certificates
2. View Certificates → Your Certificates → Import
3. Избери `pki/certs/client-[ИНДЕКС].p12`

---

## 📁 Генерирани Фајлови

```
pki/
├── finki-ca/
│   ├── certs/
│   │   └── finki-ca.cert.pem          ← Root CA сертификат
│   ├── private/
│   │   └── finki-ca.key.pem           ← Root CA private key
│   └── openssl.cnf
│
├── ib-ca/
│   ├── certs/
│   │   ├── ib-ca.cert.pem             ← IB CA сертификат
│   │   └── ib-ca-chain.cert.pem       ← Certificate chain
│   ├── private/
│   │   └── ib-ca.key.pem              ← IB CA private key
│   └── openssl.cnf
│
├── lab-ca/
│   ├── certs/
│   │   ├── lab-ca.cert.pem            ← Lab CA сертификат
│   │   └── lab-ca-chain.cert.pem      ← Certificate chain
│   ├── private/
│   │   └── lab-ca.key.pem             ← Lab CA private key
│   └── openssl.cnf
│
├── certs/
│   ├── server.cert.pem                ← Server certificate (PEM)
│   ├── server.pfx                     ← Server certificate (PFX) 🔐 password123
│   ├── server-chain.cert.pem          ← Server + chain
│   ├── client-[ИНДЕКС].cert.pem       ← Client certificate (PEM)
│   └── client-[ИНДЕКС].p12            ← Client certificate (P12) 🔐 [индекс]
│
└── private/
    ├── server.key.pem                 ← Server private key
    └── client-[ИНДЕКС].key.pem        ← Client private key
```

---

## 🔍 Команди за Верификација

### Провери Сертификат

```bash
# Основни информации
openssl x509 -in pki/certs/server.cert.pem -text -noout

# Само Subject и Issuer
openssl x509 -in pki/certs/server.cert.pem -noout -subject -issuer

# Валидност (Not Before/After)
openssl x509 -in pki/certs/server.cert.pem -noout -dates
```

### Провери Certificate Chain

```bash
# Верификација на Server Certificate
openssl verify -CAfile pki/lab-ca/certs/lab-ca-chain.cert.pem \
  pki/certs/server.cert.pem

# Верификација на Client Certificate
openssl verify -CAfile pki/lab-ca/certs/lab-ca-chain.cert.pem \
  pki/certs/client-[ИНДЕКС].cert.pem
```

### Провери PKCS#12 File

```bash
# Провери содржина на P12
openssl pkcs12 -in pki/certs/client-[ИНДЕКС].p12 -info -noout
# Password: твојот индекс
```

### Тестирај HTTPS Server

```bash
# Со curl
curl -v --cacert pki/finki-ca/certs/finki-ca.cert.pem https://localhost:5001

# Со OpenSSL
openssl s_client -connect localhost:5001 -CAfile pki/finki-ca/certs/finki-ca.cert.pem
```

---

## 🎨 Browser Screenshots Локации

За документација, направи screenshots од:

1. **Browser адресна лента со 🔒 HTTPS**
   - Отвори: https://localhost:5001
   - Screenshot на адресната лента

2. **Certificate детали во Browser**
   - Кликни на 🔒 → Certificate
   - Screenshot на certificate hierarchy

3. **Installed Client Certificate**
   - Settings → Certificates
   - Screenshot на твојот client certificate

---

## ⚠️ Troubleshooting

### Problem: "NET::ERR_CERT_AUTHORITY_INVALID"

**Причина:** Root CA не е trusted

**Решение:**
```bash
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki/finki-ca/certs/finki-ca.cert.pem
```

### Problem: "unable to get local issuer certificate"

**Причина:** Certificate chain е некомплетен

**Решение:** Користи `*-chain.cert.pem` фајлови

### Problem: Browser не го прашува за client certificate

**Причина:** Client certificate не е правилно инсталиран

**Решение:** Реинсталирај го P12 фајлот

### Problem: dotnet run не работи на HTTPS

**Причина:** PFX фајл или password е погрешен

**Решение:**
```bash
# Провери дали PFX постои
ls -la certificates/server.pfx

# Провери во appsettings.json
cat appsettings.json | grep -A5 "Certificate"
```

---

## 📚 Дополнителни Ресурси

- **Детална документација:** [PKI-SETUP-README.md](PKI-SETUP-README.md)
- **Брз старт:** [QUICK-START.md](QUICK-START.md)
- **OpenSSL Tutorial:** https://jamielinux.com/docs/openssl-certificate-authority/

---

## ✅ Checklist за Успешна Вежба

### За 100 Поени:
- [ ] FINKI Root CA генериран (самопотпишан)
- [ ] IB Intermediate CA генериран (потпишан од FINKI CA)
- [ ] Lab CA генериран (потпишан од IB CA)
- [ ] Server Certificate генериран (потпишан од Lab CA)
- [ ] Client Certificate генериран (потпишан од Lab CA)
- [ ] Root CA инсталиран во системот
- [ ] HTTPS работи на веб апликација (https://localhost:5001)
- [ ] Browser покажува 🔒 без предупредување
- [ ] Client certificate инсталиран во browser
- [ ] Сите верификации минуваат (./verify-pki.sh)

### За 50 Поени:
- [ ] FINKI Root CA генериран
- [ ] IB Intermediate CA генериран
- [ ] Client Certificate генериран
- [ ] Root CA инсталиран
- [ ] Client certificate инсталиран во browser

---

## 🎓 Оценување

Асистентот ќе провери:

1. ✅ Дали PKI хиерархијата е правилно поставена
2. ✅ Дали секој сертификат е потпишан од соодветниот CA
3. ✅ Дали certificate chain е валиден
4. ✅ Дали HTTPS работи на веб апликацијата
5. ✅ Дали browser го прифаќа сертификатот без предупредување
6. ✅ Дали client certificate е правилно инсталиран

---

**Напомена:** Овие сертификати се само за развој и тестирање. Никогаш не ги користете во продукција! 🔒

