# Quick Start Guide - Lab Exercise 4

## За 100 Поени (Целосна PKI Хиерархија)

### 1. Генерирај PKI инфраструктура

```bash
./setup-pki.sh
```

**Внеси го твојот студентски индекс кога ќе биде побарано.**

### 2. Конфигурирај .NET апликација

```bash
./configure-dotnet-https.sh
```

### 3. Верификација

```bash
./verify-pki.sh
```

### 4. Инсталирај Root CA (macOS)

```bash
sudo security add-trusted-cert -d -r trustRoot -k /Library/Keychains/System.keychain pki/finki-ca/certs/finki-ca.cert.pem
```

### 5. Стартувај апликација

```bash
dotnet run
```

### 6. Отвори во Browser

- HTTPS: https://localhost:5001
- HTTP: http://localhost:5000

### 7. Инсталирај Client Certificate

**Во Browser:**
1. Settings → Security → Manage Certificates
2. Import `pki/certs/client-[ИНДЕКС].p12`
3. Password: твојот индекс

---

## За 50 Поени (Поедноставена PKI)

### 1. Генерирај поедноставена PKI

```bash
./setup-pki-simple.sh
```

### 2. Инсталирај Root CA (macOS)

```bash
sudo security add-trusted-cert -d -r trustRoot -k /Library/Keychains/System.keychain pki-simple/finki-ca/certs/finki-ca.cert.pem
```

### 3. Инсталирај Client Certificate

**Во Browser:**
1. Settings → Security → Manage Certificates
2. Import `pki-simple/certs/client-[ИНДЕКС].p12`
3. Password: твојот индекс

---

## Troubleshooting

### Browser покажува "Not Secure"?

```bash
# Провери дали Root CA е trusted
security find-certificate -a -c "FINKI Root CA" /Library/Keychains/System.keychain

# Рестартирај browser
```

### .NET не стартува?

```bash
# Провери дали port е зафатен
lsof -i :5001

# Провери дали сертификатот постои
ls -la certificates/server.pfx
```

### Тестирај HTTPS

```bash
./test-https.sh
```

---

## Структура на Сертификати

### 100 Поени:
```
FINKI CA → IB CA → Lab CA → Server/Client
```

### 50 Поени:
```
FINKI CA → IB CA → Server/Client
```

---

## Важни Фајлови

| Фајл | Опис |
|------|------|
| `server.cert.pem` | Server certificate |
| `server.key.pem` | Server private key |
| `server.pfx` | Server certificate за .NET/IIS |
| `client-[ИНДЕКС].p12` | Client certificate за browser |
| `finki-ca.cert.pem` | Root CA certificate |

---

## Команди за Верификација

```bash
# Провери сертификат
openssl x509 -in pki/certs/server.cert.pem -text -noout

# Провери certificate chain
openssl verify -CAfile pki/lab-ca/certs/lab-ca-chain.cert.pem pki/certs/server.cert.pem

# Тестирај HTTPS
curl --cacert pki/finki-ca/certs/finki-ca.cert.pem https://localhost:5001
```

---

## Помош

За детали види: [PKI-SETUP-README.md](PKI-SETUP-README.md)

