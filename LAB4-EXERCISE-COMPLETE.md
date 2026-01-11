# ✅ Lab Exercise 4 - Complete PKI Infrastructure

## 🎉 Што е Креирано / What Was Created

Целосна PKI инфраструктура за Лабораториска Вежба 4 е успешно подготвена!

A complete PKI infrastructure for Lab Exercise 4 has been successfully prepared!

---

## 📦 Created Files Overview

### 🔧 Executable Scripts (7 files)

1. **`setup-pki.sh`** ⭐ MAIN SCRIPT (100 points)
   - Generates complete PKI hierarchy (Root → IB → Lab → Certificates)
   - Creates server and client certificates
   - Fully automated with verification

2. **`setup-pki-simple.sh`** (50 points alternative)
   - Simplified 2-level hierarchy
   - For students attempting 50-point version

3. **`configure-dotnet-https.sh`**
   - Configures .NET application for HTTPS
   - Updates appsettings.json
   - Copies certificates to correct locations

4. **`verify-pki.sh`**
   - Comprehensive PKI validation
   - Checks all certificates and chains
   - Reports errors if any

5. **`test-https.sh`**
   - Tests HTTPS connectivity
   - Shows server certificate details
   - Verifies ports are open

### 📋 Configuration Files (3 files)

6. **`pki/finki-ca/openssl.cnf`**
   - OpenSSL configuration for Root CA
   - 4096-bit RSA, 10-year validity

7. **`pki/ib-ca/openssl.cnf`**
   - OpenSSL configuration for IB Intermediate CA
   - 2048-bit RSA, 5-year validity

8. **`pki/lab-ca/openssl.cnf`**
   - OpenSSL configuration for Lab CA
   - 2048-bit RSA, 3-year validity
   - Includes SAN (Subject Alternative Name) for localhost

### 📚 Documentation Files (5 files)

9. **`PKI-SETUP-README.md`** - Comprehensive guide (Macedonian)
   - Detailed step-by-step instructions
   - Troubleshooting section
   - Certificate structure explanation

10. **`QUICK-START.md`** - Quick reference (Macedonian/English)
    - One-page quick start guide
    - Command cheat sheet
    - Common commands

11. **`VISUAL-GUIDE.md`** - Visual guide (Macedonian)
    - Visual PKI hierarchy diagrams
    - Screenshot instructions
    - Checklist for completion

12. **`README-PKI.md`** - Technical reference (English)
    - Technical details
    - OpenSSL commands
    - Browser configuration

13. **`LAB4-EXERCISE-COMPLETE.md`** - This file
    - Complete overview
    - Usage instructions
    - File listing

### 🔒 Security Files (1 file)

14. **`.gitignore`**
    - Protects private keys from being committed
    - Excludes generated certificates
    - Keeps only configuration files in git

---

## 🚀 How to Use - Step by Step

### Option A: 100 Points (Full PKI with 3-level hierarchy)

```bash
# Step 1: Generate PKI infrastructure
./setup-pki.sh
# When prompted, enter your student index (e.g., 123456)

# Step 2: Verify everything is correct
./verify-pki.sh

# Step 3: Configure .NET application for HTTPS
./configure-dotnet-https.sh

# Step 4: Trust the Root CA certificate (macOS)
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki/finki-ca/certs/finki-ca.cert.pem

# Step 5: Start the application
dotnet run

# Step 6: Test HTTPS (in another terminal)
./test-https.sh
# or open browser: https://localhost:5001

# Step 7: Import client certificate to browser
# File: pki/certs/client-[YOUR-INDEX].p12
# Password: your student index
```

### Option B: 50 Points (Simplified PKI)

```bash
# Step 1: Generate simplified PKI
./setup-pki-simple.sh
# Enter your student index when prompted

# Step 2: Trust the Root CA
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki-simple/finki-ca/certs/finki-ca.cert.pem

# Step 3: Import client certificate to browser
# File: pki-simple/certs/client-[YOUR-INDEX].p12
# Password: your student index
```

---

## 📊 What Gets Generated

### For 100 Points:

```
pki/
├── finki-ca/                          # Root CA
│   ├── certs/
│   │   └── finki-ca.cert.pem         ← Install this in system trust store
│   ├── private/
│   │   └── finki-ca.key.pem          ← Keep secure!
│   ├── newcerts/                      # CA database
│   ├── index.txt                      # Certificate index
│   ├── serial                         # Serial number tracker
│   └── openssl.cnf
│
├── ib-ca/                             # IB Intermediate CA
│   ├── certs/
│   │   ├── ib-ca.cert.pem
│   │   └── ib-ca-chain.cert.pem
│   ├── private/
│   │   └── ib-ca.key.pem
│   └── ...
│
├── lab-ca/                            # Lab CA
│   ├── certs/
│   │   ├── lab-ca.cert.pem
│   │   └── lab-ca-chain.cert.pem     ← Complete chain: Lab→IB→FINKI
│   ├── private/
│   │   └── lab-ca.key.pem
│   └── ...
│
├── certs/                             # Generated certificates
│   ├── server.cert.pem               # Server certificate (PEM)
│   ├── server.pfx                    # Server certificate (PFX) 🔑 password123
│   ├── server-chain.cert.pem         # Server + full chain
│   ├── client-[INDEX].cert.pem       # Your client certificate
│   └── client-[INDEX].p12            # For browser import 🔑 [your index]
│
└── private/                           # Private keys (DO NOT SHARE!)
    ├── server.key.pem
    └── client-[INDEX].key.pem

certificates/                          # Copies for .NET
    ├── server.pfx                    ← Used by Kestrel
    ├── server.cert.pem
    ├── server.key.pem
    └── *-chain.cert.pem
```

---

## 🎯 Achievement Checklist

### For 100 Points:

- [ ] ✅ FINKI Root CA generated (self-signed, 4096-bit)
- [ ] ✅ IB Intermediate CA generated (signed by FINKI CA)
- [ ] ✅ Lab CA generated (signed by IB CA)
- [ ] ✅ Server certificate generated (signed by Lab CA)
- [ ] ✅ Client certificate generated (signed by Lab CA)
- [ ] ✅ All certificates verified with `./verify-pki.sh`
- [ ] ✅ Root CA installed in system trust store
- [ ] ✅ HTTPS working on web application (https://localhost:5001)
- [ ] ✅ Browser shows 🔒 without warnings
- [ ] ✅ Client certificate imported to browser
- [ ] ✅ Certificate hierarchy visible in browser

### For 50 Points:

- [ ] ✅ FINKI Root CA generated
- [ ] ✅ IB Intermediate CA generated
- [ ] ✅ Client certificate generated
- [ ] ✅ Root CA trusted in system
- [ ] ✅ Client certificate installed in browser

---

## 🔍 Verification Commands

### Check if Root CA is trusted (macOS)
```bash
security find-certificate -a -c "FINKI Root CA" /Library/Keychains/System.keychain
```

### Verify certificate chain
```bash
# Full verification
./verify-pki.sh

# Manual verification
openssl verify -CAfile pki/lab-ca/certs/lab-ca-chain.cert.pem \
  pki/certs/server.cert.pem
```

### Test HTTPS endpoint
```bash
# Quick test
./test-https.sh

# Manual test with curl
curl --cacert pki/finki-ca/certs/finki-ca.cert.pem https://localhost:5001

# Detailed SSL connection test
openssl s_client -connect localhost:5001 \
  -CAfile pki/finki-ca/certs/finki-ca.cert.pem
```

### View certificate details
```bash
# Server certificate
openssl x509 -in pki/certs/server.cert.pem -text -noout | less

# Just the subject and issuer
openssl x509 -in pki/certs/server.cert.pem -noout -subject -issuer

# Validity dates
openssl x509 -in pki/certs/server.cert.pem -noout -dates
```

---

## 🌐 Browser Import Instructions

### Chrome / Microsoft Edge / Brave

1. Open Settings
2. Search for "certificates"
3. Click "Manage certificates" or "Security" → "Manage certificates"
4. Go to "Your Certificates" or "Personal"
5. Click "Import"
6. Select: `pki/certs/client-[YOUR-INDEX].p12`
7. Enter password: your student index
8. Restart browser

### Firefox

1. Settings → Privacy & Security
2. Scroll down to "Certificates"
3. Click "View Certificates"
4. Go to "Your Certificates" tab
5. Click "Import"
6. Select: `pki/certs/client-[YOUR-INDEX].p12`
7. Enter password: your student index
8. Restart browser

### Safari (macOS)

1. Double-click: `pki/certs/client-[YOUR-INDEX].p12`
2. It will open Keychain Access
3. Enter password: your student index
4. Certificate is now installed
5. Restart Safari

---

## 🎓 For Lab Submission

### What to Demonstrate:

1. **PKI Hierarchy** - Show the certificate chain:
   ```bash
   ./verify-pki.sh
   ```

2. **HTTPS Working** - Open browser at:
   ```
   https://localhost:5001
   ```
   Show the 🔒 icon (no warnings)

3. **Certificate Details** - Click on 🔒 and show:
   - Server certificate issued by Lab CA
   - Lab CA issued by IB CA
   - IB CA issued by FINKI Root CA

4. **Client Certificate** - Show in browser:
   - Settings → Certificates → Your Certificates
   - Show your client certificate

5. **Command Line Verification**:
   ```bash
   # Show full chain
   openssl x509 -in pki/certs/server.cert.pem -noout -subject -issuer
   openssl x509 -in pki/lab-ca/certs/lab-ca.cert.pem -noout -subject -issuer
   openssl x509 -in pki/ib-ca/certs/ib-ca.cert.pem -noout -subject -issuer
   openssl x509 -in pki/finki-ca/certs/finki-ca.cert.pem -noout -subject -issuer
   ```

### Screenshots to Take:

1. Browser address bar showing `https://localhost:5001` with 🔒
2. Certificate viewer showing full chain
3. Terminal output of `./verify-pki.sh`
4. Client certificate in browser settings

---

## 🐛 Common Issues & Solutions

### Issue: Permission denied on scripts
```bash
chmod +x *.sh
```

### Issue: Root CA not trusted
```bash
# macOS
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki/finki-ca/certs/finki-ca.cert.pem

# May need to restart browser
```

### Issue: Port 5001 already in use
```bash
# Find what's using the port
lsof -i :5001

# Kill the process (replace PID)
kill -9 <PID>
```

### Issue: dotnet command not found
```bash
# Install .NET SDK from:
# https://dotnet.microsoft.com/download
```

### Issue: OpenSSL not found
```bash
# macOS
brew install openssl

# Linux
sudo apt-get install openssl
```

---

## 🔒 Security Reminders

⚠️ **IMPORTANT:**

1. These certificates are for **DEVELOPMENT ONLY**
2. **NEVER** use in production
3. **NEVER** commit private keys to git (protected by .gitignore)
4. **NEVER** share private keys
5. The password "password123" for server.pfx is for testing only

Private keys are in:
- `pki/*/private/*.key.pem` - Keep secure!
- `pki/private/*.key.pem` - Keep secure!

---

## 📚 Documentation Files Reference

| File | Purpose |
|------|---------|
| `PKI-SETUP-README.md` | Full detailed guide (Macedonian) |
| `QUICK-START.md` | Quick reference guide |
| `VISUAL-GUIDE.md` | Visual step-by-step with diagrams |
| `README-PKI.md` | Technical reference (English) |
| `LAB4-EXERCISE-COMPLETE.md` | This file - overview |

---

## 🎯 Next Steps

1. **Run the setup:**
   ```bash
   ./setup-pki.sh
   ```

2. **Read the guide:**
   - Quick start: `QUICK-START.md`
   - Visual guide: `VISUAL-GUIDE.md`
   - Full details: `PKI-SETUP-README.md`

3. **Configure and test:**
   ```bash
   ./configure-dotnet-https.sh
   dotnet run
   ./test-https.sh
   ```

4. **Import certificates:**
   - Trust Root CA in system
   - Import client certificate to browser

5. **Verify everything:**
   ```bash
   ./verify-pki.sh
   ```

---

## 💡 Tips for Success

1. **Keep track of your student index** - you'll need it multiple times
2. **Don't skip the verification steps** - run `./verify-pki.sh`
3. **Make sure Root CA is trusted** - otherwise browser will show warnings
4. **Restart your browser** after importing certificates
5. **Take screenshots** for your lab report
6. **Read the error messages** - they usually point to the solution

---

## ✨ Summary

You now have:
- ✅ Complete automated PKI setup
- ✅ Proper certificate hierarchy
- ✅ HTTPS-enabled web application
- ✅ Verification tools
- ✅ Comprehensive documentation
- ✅ Both 100-point and 50-point versions

**Everything you need to complete Lab Exercise 4 successfully!** 🎉

---

## 📞 Need Help?

If you encounter issues:
1. Check `PKI-SETUP-README.md` troubleshooting section
2. Run `./verify-pki.sh` to identify problems
3. Check error messages carefully
4. Make sure all prerequisites are installed
5. Contact your lab assistant

---

**Good luck with your lab exercise!** 🚀🔒

**Успех со вежбата!** 🎓

