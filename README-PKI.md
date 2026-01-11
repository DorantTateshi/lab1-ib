# PKI Infrastructure Setup - Lab Exercise 4

## 📋 Summary

This repository contains a complete PKI (Public Key Infrastructure) implementation for Lab Exercise 4, including automated scripts to generate a certificate hierarchy and configure an ASP.NET Core web application for HTTPS.

## 🎯 What's Included

### Automated Setup Scripts

1. **`setup-pki.sh`** - Full PKI setup (100 points)
   - Creates complete 3-level CA hierarchy
   - Generates server and client certificates
   - Automated certificate chain verification

2. **`setup-pki-simple.sh`** - Simplified PKI (50 points)
   - Creates 2-level CA hierarchy
   - Generates client certificate only

3. **`configure-dotnet-https.sh`** - .NET HTTPS configuration
   - Configures Kestrel web server
   - Updates appsettings.json
   - Prepares certificates for use

4. **`verify-pki.sh`** - Verification script
   - Validates all certificates
   - Checks certificate chains
   - Reports any issues

5. **`test-https.sh`** - HTTPS testing
   - Tests HTTPS endpoints
   - Verifies certificate installation
   - Shows server certificate details

### Configuration Files

- **OpenSSL configurations** for each CA level
- **Certificate chain files** for proper validation
- **.gitignore** to protect private keys

### Documentation

- **PKI-SETUP-README.md** - Comprehensive guide (Macedonian)
- **QUICK-START.md** - Quick reference (Macedonian)
- **VISUAL-GUIDE.md** - Visual step-by-step guide (Macedonian)
- **README-PKI.md** - This file (English)

## 🚀 Quick Start

### For 100 Points (Full PKI Hierarchy)

```bash
# 1. Generate PKI infrastructure
./setup-pki.sh
# Enter your student index when prompted

# 2. Verify certificates
./verify-pki.sh

# 3. Configure .NET application
./configure-dotnet-https.sh

# 4. Trust Root CA (macOS)
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki/finki-ca/certs/finki-ca.cert.pem

# 5. Start application
dotnet run

# 6. Test HTTPS
./test-https.sh
# or open: https://localhost:5001

# 7. Import client certificate to browser
# Import: pki/certs/client-[INDEX].p12
# Password: your student index
```

### For 50 Points (Simplified PKI)

```bash
# 1. Generate simplified PKI
./setup-pki-simple.sh

# 2. Trust Root CA
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki-simple/finki-ca/certs/finki-ca.cert.pem

# 3. Import client certificate to browser
# Import: pki-simple/certs/client-[INDEX].p12
```

## 📊 PKI Hierarchy

### 100 Points Version

```
FINKI Root CA (self-signed, 4096-bit, 10 years)
    └── IB Intermediate CA (2048-bit, 5 years)
        └── Lab CA (2048-bit, 3 years)
            ├── Server Certificate (localhost, 1 year)
            └── Client Certificate (studentX@..., 1 year)
```

### 50 Points Version

```
FINKI Root CA (self-signed, 4096-bit, 10 years)
    └── IB Intermediate CA (2048-bit, 5 years)
        ├── Server Certificate (optional)
        └── Client Certificate (1 year)
```

## 📁 Generated Files Structure

```
pki/
├── finki-ca/           # Root Certificate Authority
│   ├── certs/
│   │   └── finki-ca.cert.pem
│   ├── private/
│   │   └── finki-ca.key.pem
│   └── openssl.cnf
│
├── ib-ca/              # IB Intermediate CA
│   ├── certs/
│   │   ├── ib-ca.cert.pem
│   │   └── ib-ca-chain.cert.pem
│   └── private/
│       └── ib-ca.key.pem
│
├── lab-ca/             # Lab CA (for 100 points)
│   ├── certs/
│   │   ├── lab-ca.cert.pem
│   │   └── lab-ca-chain.cert.pem
│   └── private/
│       └── lab-ca.key.pem
│
├── certs/              # End-entity certificates
│   ├── server.cert.pem     # Server certificate
│   ├── server.pfx          # Server cert for .NET (password: password123)
│   ├── client-[ID].cert.pem
│   └── client-[ID].p12     # Client cert for browser (password: student ID)
│
└── private/            # Private keys
    ├── server.key.pem
    └── client-[ID].key.pem

certificates/           # Certificates for .NET application
    ├── server.pfx
    ├── server.cert.pem
    └── *-chain.cert.pem
```

## 🔍 Certificate Verification

### Check Certificate Details

```bash
# View certificate information
openssl x509 -in pki/certs/server.cert.pem -text -noout

# Check validity dates
openssl x509 -in pki/certs/server.cert.pem -noout -dates

# View subject and issuer
openssl x509 -in pki/certs/server.cert.pem -noout -subject -issuer
```

### Verify Certificate Chain

```bash
# Verify server certificate
openssl verify -CAfile pki/lab-ca/certs/lab-ca-chain.cert.pem \
  pki/certs/server.cert.pem

# Verify client certificate
openssl verify -CAfile pki/lab-ca/certs/lab-ca-chain.cert.pem \
  pki/certs/client-[ID].cert.pem
```

### Test HTTPS Connection

```bash
# Using curl
curl --cacert pki/finki-ca/certs/finki-ca.cert.pem https://localhost:5001

# Using OpenSSL
openssl s_client -connect localhost:5001 \
  -CAfile pki/finki-ca/certs/finki-ca-chain.cert.pem
```

## 🌐 Browser Configuration

### Trusting Root CA

#### macOS
```bash
sudo security add-trusted-cert -d -r trustRoot \
  -k /Library/Keychains/System.keychain \
  pki/finki-ca/certs/finki-ca.cert.pem
```

#### Linux (Ubuntu/Debian)
```bash
sudo cp pki/finki-ca/certs/finki-ca.cert.pem \
  /usr/local/share/ca-certificates/finki-ca.crt
sudo update-ca-certificates
```

#### Windows (PowerShell as Administrator)
```powershell
certutil -addstore -f "ROOT" pki\finki-ca\certs\finki-ca.cert.pem
```

### Importing Client Certificate

#### Chrome / Edge
1. Settings → Privacy and Security → Security
2. Manage Certificates → Import
3. Select `pki/certs/client-[ID].p12`
4. Enter password: your student index

#### Firefox
1. Settings → Privacy & Security → Certificates
2. View Certificates → Your Certificates → Import
3. Select `pki/certs/client-[ID].p12`
4. Enter password: your student index

#### Safari (macOS)
1. Double-click `pki/certs/client-[ID].p12`
2. Enter password when prompted
3. Certificate will be added to Keychain Access

## ⚙️ .NET Configuration

The application is configured to run on:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

Configuration is in `appsettings.json`:

```json
{
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://localhost:5000"
      },
      "Https": {
        "Url": "https://localhost:5001",
        "Certificate": {
          "Path": "./certificates/server.pfx",
          "Password": "password123"
        }
      }
    }
  }
}
```

## 🐛 Troubleshooting

### Issue: Browser shows "Not Secure"
**Solution:** Trust the Root CA certificate in your system's trust store

### Issue: "NET::ERR_CERT_AUTHORITY_INVALID"
**Solution:** Make sure Root CA is properly installed and trusted

### Issue: Certificate verification failed
**Solution:** Check that the certificate chain is complete

### Issue: .NET app won't start with HTTPS
**Solution:** 
- Verify PFX file exists: `ls -la certificates/server.pfx`
- Check password in appsettings.json
- Verify port 5001 is available: `lsof -i :5001`

### Issue: "unable to get local issuer certificate"
**Solution:** Use the `-chain.cert.pem` files which include all intermediates

## 🔒 Security Notes

⚠️ **IMPORTANT:** These certificates are for DEVELOPMENT and TESTING ONLY!

- **Never use these certificates in production**
- Keep private keys secure and private
- Don't commit private keys to version control (.gitignore protects them)
- Don't share private keys over insecure channels
- The Root CA private key should be stored securely offline in production

## 📚 Requirements Met

### For 100 Points:
✅ Root Certificate Authority (FINKI CA) - self-signed  
✅ First Intermediate CA (IB CA) - signed by FINKI CA  
✅ Second Intermediate CA (Lab CA) - signed by IB CA  
✅ Server Certificate - signed by Lab CA  
✅ Client Certificate - signed by Lab CA  
✅ Web server configured for HTTPS  
✅ Working HTTPS with valid certificate chain  

### For 50 Points:
✅ Root Certificate Authority (FINKI CA) - self-signed  
✅ Intermediate CA (IB CA) - signed by FINKI CA  
✅ Client Certificate - signed by IB CA  
✅ Client certificate installed in browser  

## 📖 Additional Resources

- [OpenSSL Certificate Authority Guide](https://jamielinux.com/docs/openssl-certificate-authority/)
- [ASP.NET Core HTTPS Configuration](https://learn.microsoft.com/en-us/aspnet/core/security/enforcing-ssl)
- [X.509 Certificate Structure](https://tools.ietf.org/html/rfc5280)

## 📝 License

This is educational material for Lab Exercise 4. Use for learning purposes only.

---

**Created for:** Информациска Безбедност (Information Security)  
**Institution:** ФИНКИ (FCSE), УКИМ (UKIM)  
**Lab Exercise:** 4 - PKI Infrastructure

