# 🚀 START HERE - Lab Exercise 4

## Добредојдовте / Welcome!

Ова е автоматизирана PKI инфраструктура за Лабораториска Вежба 4.

This is an automated PKI infrastructure for Lab Exercise 4.

---

## 📍 You Are Here

```
┌─────────────────────────────────────────┐
│  START-HERE.md  ← YOU ARE HERE          │
│  Quick navigation to everything         │
└─────────────────────────────────────────┘
```

---

## 🎯 What Do You Want to Do?

### 1️⃣ I want to start immediately (100 points)
```bash
./setup-pki.sh
```
Then read: **QUICK-START.md**

### 2️⃣ I want to do the simple version (50 points)
```bash
./setup-pki-simple.sh
```
Then read: **QUICK-START.md** (50 points section)

### 3️⃣ I want to understand everything first
Read: **PKI-SETUP-README.md** (comprehensive guide in Macedonian)

### 4️⃣ I want visual guides and screenshots
Read: **VISUAL-GUIDE.md** (visual step-by-step)

### 5️⃣ I want technical details
Read: **README-PKI.md** (technical reference in English)

### 6️⃣ I want to see what was created
Read: **LAB4-EXERCISE-COMPLETE.md** (complete overview)

---

## 📋 Available Scripts

| Script | Purpose | When to Use |
|--------|---------|-------------|
| `setup-pki.sh` | Generate full PKI (100 pts) | First step for 100 points |
| `setup-pki-simple.sh` | Generate simple PKI (50 pts) | First step for 50 points |
| `configure-dotnet-https.sh` | Configure .NET for HTTPS | After setup-pki.sh |
| `verify-pki.sh` | Verify all certificates | After generation |
| `test-https.sh` | Test HTTPS connection | After dotnet run |

---

## 📚 Documentation Files

| File | Language | Content |
|------|----------|---------|
| **START-HERE.md** | 🇲🇰 🇬🇧 | Navigation (this file) |
| **QUICK-START.md** | 🇲🇰 | One-page quick reference |
| **PKI-SETUP-README.md** | 🇲🇰 | Complete detailed guide |
| **VISUAL-GUIDE.md** | 🇲🇰 | Visual step-by-step |
| **README-PKI.md** | 🇬🇧 | Technical reference |
| **LAB4-EXERCISE-COMPLETE.md** | 🇲🇰 🇬🇧 | Complete overview |

---

## ⚡ Quick Start (100 Points)

```bash
# 1. Generate PKI
./setup-pki.sh

# 2. Verify
./verify-pki.sh

# 3. Configure HTTPS
./configure-dotnet-https.sh

# 4. Trust Root CA (macOS)
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki/finki-ca/certs/finki-ca.cert.pem

# 5. Start app
dotnet run

# 6. Test (in another terminal)
./test-https.sh
```

Then import client certificate to browser:
- File: `pki/certs/client-[ИНДЕКС].p12`
- Password: your student index

---

## ⚡ Quick Start (50 Points)

```bash
# 1. Generate simple PKI
./setup-pki-simple.sh

# 2. Trust Root CA
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki-simple/finki-ca/certs/finki-ca.cert.pem

# 3. Import client certificate to browser
# File: pki-simple/certs/client-[ИНДЕКС].p12
# Password: your student index
```

---

## 🎯 What Gets Generated?

### 100 Points:
```
FINKI Root CA → IB CA → Lab CA → Server/Client Certificates
```

### 50 Points:
```
FINKI Root CA → IB CA → Client Certificate
```

---

## 📖 Recommended Reading Order

### For Beginners:
1. **START-HERE.md** (this file) ← You are here
2. **QUICK-START.md** - Get started quickly
3. **VISUAL-GUIDE.md** - Visual walkthrough
4. **PKI-SETUP-README.md** - When you need details

### For Advanced Users:
1. **START-HERE.md** (this file)
2. **README-PKI.md** - Technical details
3. **LAB4-EXERCISE-COMPLETE.md** - Complete reference

---

## ❓ Common Questions

### Q: Which version should I do?
**A:** Go for 100 points! The scripts do all the work for you.

### Q: How long does it take?
**A:** 
- Running the scripts: ~2-3 minutes
- Trust CA + import certificates: ~5 minutes
- Testing and verification: ~5 minutes
- **Total: ~15 minutes**

### Q: What if something goes wrong?
**A:** 
1. Read error message carefully
2. Run `./verify-pki.sh`
3. Check troubleshooting in `PKI-SETUP-README.md`
4. All scripts have error handling and helpful messages

### Q: Can I start over?
**A:** Yes! Just delete the `pki/` directory and run the script again.
```bash
rm -rf pki/ certificates/
./setup-pki.sh
```

### Q: Do I need to know OpenSSL?
**A:** No! The scripts handle everything. But if you want to learn, check `README-PKI.md`.

---

## 🔧 Prerequisites

Make sure you have:
- ✅ OpenSSL installed (`openssl version`)
- ✅ .NET SDK installed (`dotnet --version`)
- ✅ Terminal/bash access
- ✅ sudo access (for trusting Root CA)

Check if you're ready:
```bash
openssl version
dotnet --version
```

---

## 🎓 For Lab Submission

You need to demonstrate:
1. ✅ PKI hierarchy created
2. ✅ Certificate chain verified
3. ✅ HTTPS working (https://localhost:5001)
4. ✅ Browser shows 🔒 (no warnings)
5. ✅ Client certificate installed in browser

Use these commands:
```bash
./verify-pki.sh              # Verify PKI
./test-https.sh              # Test HTTPS
```

---

## 🆘 Need Help?

### Quick Fixes:
```bash
# Make scripts executable
chmod +x *.sh

# Check what's running on port 5001
lsof -i :5001

# View certificate details
openssl x509 -in pki/certs/server.cert.pem -text -noout | less
```

### Where to Find Help:
1. **Error messages** - Read them carefully!
2. **Verification script** - `./verify-pki.sh`
3. **Troubleshooting** - `PKI-SETUP-README.md` section
4. **Lab assistant** - If all else fails

---

## 🎯 Success Checklist

Before you're done, verify:

- [ ] All scripts executed without errors
- [ ] `./verify-pki.sh` passes all checks
- [ ] Root CA is trusted in system
- [ ] `dotnet run` starts without errors
- [ ] `./test-https.sh` passes
- [ ] Browser opens https://localhost:5001 with 🔒
- [ ] Client certificate is in browser
- [ ] You can explain the PKI hierarchy

---

## 🚀 Ready to Begin?

### 100 Points (Recommended):
```bash
./setup-pki.sh
```

### 50 Points:
```bash
./setup-pki-simple.sh
```

---

## 📞 Quick Reference

| Task | Command |
|------|---------|
| Generate PKI | `./setup-pki.sh` |
| Verify PKI | `./verify-pki.sh` |
| Configure HTTPS | `./configure-dotnet-https.sh` |
| Test HTTPS | `./test-https.sh` |
| Start app | `dotnet run` |
| View cert | `openssl x509 -in [FILE] -text -noout` |

---

**Успех! / Good luck!** 🎉

---

*Created for: Lab Exercise 4 - PKI Infrastructure*  
*Course: Информациска Безбедност (Information Security)*  
*Institution: ФИНКИ, УКИМ*

