# PKI Infrastructure Setup - Lab Exercise 4

## Преглед / Overview

Оваа лабораториска вежба ја поставува целосна PKI (Public Key Infrastructure) хиерархија според следната структура:

```
FINKI CA (Root Certificate Authority - самопотпишан)
    ├── IB CA (Intermediate Certificate Authority)
    │   └── Lab CA (Intermediate Certificate Authority)
    │       ├── Server Certificate (за HTTPS)
    │       └── Client Certificate (за автентикација)
```

## Предуслови / Prerequisites

- OpenSSL инсталиран на системот
- .NET SDK (6.0 или понов)
- Пристап до терминал/конзола
- sudo пристап за инсталација на root сертификат (опционално)

## Чекор 1: Генерирање на PKI Инфраструктура

Извршете го главниот setup скрипт:

```bash
./setup-pki.sh
```

Ќе биде побарано да го внесете вашиот студентски индекс. Скриптот ќе генерира:

### Генерирани Сертификати:

1. **FINKI Root CA** (самопотпишан)
   - Локација: `pki/finki-ca/certs/finki-ca.cert.pem`
   - Валидност: 10 години
   - Клучна должина: 4096 бита

2. **IB Intermediate CA** (потпишан од FINKI CA)
   - Локација: `pki/ib-ca/certs/ib-ca.cert.pem`
   - Валидност: 5 години
   - Клучна должина: 2048 бита

3. **Lab CA** (потпишан од IB CA)
   - Локација: `pki/lab-ca/certs/lab-ca.cert.pem`
   - Валидност: 3 години
   - Клучна должина: 2048 бита

4. **Server Certificate** (за HTTPS)
   - Локација: `pki/certs/server.cert.pem`
   - PFX формат: `pki/certs/server.pfx` (password: `password123`)
   - Валидност: 1 година
   - Common Name: `localhost`

5. **Client Certificate** (за автентикација)
   - Локација: `pki/certs/client-[ИНДЕКС].cert.pem`
   - P12 формат: `pki/certs/client-[ИНДЕКС].p12` (password: вашиот индекс)
   - Валидност: 1 година

## Чекор 2: Инсталација на Root CA Сертификат

За да го верифицира системот вашиот CA, треба да го додадете Root CA сертификатот во системскиот trust store.

### macOS:
```bash
sudo security add-trusted-cert -d -r trustRoot -k /Library/Keychains/System.keychain pki/finki-ca/certs/finki-ca.cert.pem
```

### Linux (Ubuntu/Debian):
```bash
sudo cp pki/finki-ca/certs/finki-ca.cert.pem /usr/local/share/ca-certificates/finki-ca.crt
sudo update-ca-certificates
```

### Windows (PowerShell како Administrator):
```powershell
certutil -addstore -f "ROOT" pki\finki-ca\certs\finki-ca.cert.pem
```

## Чекор 3: Конфигурација на .NET Апликација

Извршете го конфигурискиот скрипт:

```bash
./configure-dotnet-https.sh
```

Овој скрипт:
- Ги копира потребните сертификати во `certificates/` директориумот
- Го ажурира `appsettings.json` за да користи HTTPS
- Ги конфигурира Kestrel endpoints

## Чекор 4: Стартување на Апликацијата

```bash
dotnet run
```

Апликацијата ќе биде достапна на:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

## Чекор 5: Инсталација на Client Certificate во Browser

### Google Chrome / Microsoft Edge:

1. Отворете Settings → Privacy and Security → Security → Manage Certificates
2. Кликнете "Import"
3. Изберете `pki/certs/client-[ИНДЕКС].p12`
4. Внесете password: вашиот студентски индекс
5. Кликнете "OK"

### Mozilla Firefox:

1. Отворете Settings → Privacy & Security → Certificates → View Certificates
2. Кликнете на "Your Certificates" таб
3. Кликнете "Import"
4. Изберете `pki/certs/client-[ИНДЕКС].p12`
5. Внесете password: вашиот студентски индекс

### Safari (macOS):

1. Двоен клик на `pki/certs/client-[ІНДЕКС].p12`
2. Внесете password кога ќе биде побарано
3. Сертификатот ќе биде додаден во Keychain Access

## Верификација / Verification

### Провери дали HTTPS работи:

```bash
curl --cacert pki/finki-ca/certs/finki-ca.cert.pem https://localhost:5001
```

### Провери го certificate chain-от:

```bash
# Провери Server Certificate
openssl verify -CAfile pki/lab-ca/certs/lab-ca-chain.cert.pem pki/certs/server.cert.pem

# Провери Client Certificate
openssl verify -CAfile pki/lab-ca/certs/lab-ca-chain.cert.pem pki/certs/client-[ИНДЕКС].cert.pem
```

### Погледни детали на сертификат:

```bash
# Server Certificate детали
openssl x509 -in pki/certs/server.cert.pem -text -noout

# Client Certificate детали
openssl x509 -in pki/certs/client-[ИНДЕКС].cert.pem -text -noout

# FINKI Root CA детали
openssl x509 -in pki/finki-ca/certs/finki-ca.cert.pem -text -noout
```

## Структура на Директориуми

```
pki/
├── finki-ca/              # Root CA
│   ├── certs/
│   │   └── finki-ca.cert.pem
│   ├── private/
│   │   └── finki-ca.key.pem
│   ├── newcerts/
│   ├── index.txt
│   ├── serial
│   └── openssl.cnf
├── ib-ca/                 # IB Intermediate CA
│   ├── certs/
│   │   ├── ib-ca.cert.pem
│   │   └── ib-ca-chain.cert.pem
│   ├── private/
│   │   └── ib-ca.key.pem
│   ├── csr/
│   └── openssl.cnf
├── lab-ca/                # Lab CA
│   ├── certs/
│   │   ├── lab-ca.cert.pem
│   │   └── lab-ca-chain.cert.pem
│   ├── private/
│   │   └── lab-ca.key.pem
│   └── openssl.cnf
├── certs/                 # End-entity certificates
│   ├── server.cert.pem
│   ├── server.pfx
│   ├── client-[ИНДЕКС].cert.pem
│   └── client-[ИНДЕКС].p12
└── private/               # Private keys
    ├── server.key.pem
    └── client-[ИНДЕКС].key.pem
```

## Дополнителни Скрипти

### `verify-pki.sh` - Верификација на PKI

```bash
./verify-pki.sh
```

Проверува дали целата PKI хиерархија е правилно поставена.

### `test-https.sh` - Тестирање на HTTPS

```bash
./test-https.sh
```

Тестира дали HTTPS серверот работи правилно.

## Troubleshooting

### Problem: "certificate verify failed"

**Решение:** Осигурајте се дека Root CA е инсталиран во системскиот trust store.

### Problem: "unable to get local issuer certificate"

**Решение:** Проверете дали сите intermediate сертификати се вклучени во certificate chain.

### Problem: Browser не го прифаќа сертификатот

**Решение:** 
1. Проверете дали сертификатот важи (Not Before/Not After dates)
2. Проверете дали Common Name одговара на hostname
3. Проверете дали Root CA е trusted

### Problem: .NET апликацијата не стартува со HTTPS

**Решение:**
1. Проверете дали PFX фајлот постои
2. Проверете дали password-от е точен
3. Проверете дали port 5001 е слободен: `lsof -i :5001`

## Важни Информации за Безбедност

⚠️ **ВАЖНО:** Овие сертификати се само за тестирање и развој!

- Никогаш не користете ги овие сертификати во продукција
- Чувајте ги private keys како тајни
- Root CA private key треба да биде безбедно зачуван
- Не споделувајте private keys преку незабезбедени канали

## Референци

- [OpenSSL PKI Tutorial](https://jamielinux.com/docs/openssl-certificate-authority/)
- [.NET HTTPS Configuration](https://learn.microsoft.com/en-us/aspnet/core/security/enforcing-ssl)
- [Certificate Chain Verification](https://www.openssl.org/docs/man1.1.1/man1/verify.html)

## Критериуми за Оценување

### 100 Поени:
- ✅ FINKI Root CA (самопотпишан)
- ✅ IB Intermediate CA (потпишан од FINKI CA)
- ✅ Lab CA (потпишан од IB CA)
- ✅ Server Certificate (потпишан од Lab CA)
- ✅ Client Certificate (потпишан од Lab CA)
- ✅ HTTPS конфигурација на веб апликација
- ✅ Целосна верификација на certificate chain

### 50 Поени:
- ✅ FINKI Root CA (самопотпишан)
- ✅ IB CA (потпишан од FINKI CA)
- ✅ Client Certificate (потпишан од IB CA)
- ✅ Инсталација на клиентски сертификат во browser

## Контакт

За прашања или проблеми, контактирајте го асистентот на ИБ.

