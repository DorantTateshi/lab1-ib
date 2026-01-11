#!/bin/bash

# PKI Infrastructure Setup Script for Lab Exercise 4
# This script creates a complete PKI hierarchy:
# FINKI CA (Root) -> IB CA (Intermediate) -> Lab CA (Intermediate) -> Server/Client Certificates

set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo -e "${GREEN}======================================${NC}"
echo -e "${GREEN}PKI Infrastructure Setup${NC}"
echo -e "${GREEN}======================================${NC}"

# Prompt for student index
read -p "Enter your student index (e.g., 123456): " STUDENT_INDEX
if [ -z "$STUDENT_INDEX" ]; then
    echo -e "${RED}Error: Student index is required${NC}"
    exit 1
fi

# Set variables
PKI_DIR="./pki"
FINKI_CA_DIR="$PKI_DIR/finki-ca"
IB_CA_DIR="$PKI_DIR/ib-ca"
LAB_CA_DIR="$PKI_DIR/lab-ca"
CERTS_DIR="$PKI_DIR/certs"
PRIVATE_DIR="$PKI_DIR/private"

# Create directory structure
echo -e "\n${YELLOW}[1/7] Creating directory structure...${NC}"
mkdir -p $FINKI_CA_DIR/{certs,crl,newcerts,private}
mkdir -p $IB_CA_DIR/{certs,crl,newcerts,private}
mkdir -p $LAB_CA_DIR/{certs,crl,newcerts,private}
mkdir -p $CERTS_DIR
mkdir -p $PRIVATE_DIR

# Initialize database files
touch $FINKI_CA_DIR/index.txt
touch $IB_CA_DIR/index.txt
touch $LAB_CA_DIR/index.txt

echo 1000 > $FINKI_CA_DIR/serial
echo 1000 > $IB_CA_DIR/serial
echo 1000 > $LAB_CA_DIR/serial

chmod 700 $FINKI_CA_DIR/private $IB_CA_DIR/private $LAB_CA_DIR/private $PRIVATE_DIR

echo -e "${GREEN}✓ Directory structure created${NC}"

# ============================================
# Step 2: Generate FINKI Root CA
# ============================================
echo -e "\n${YELLOW}[2/7] Generating FINKI Root CA (self-signed)...${NC}"

openssl genrsa -out $FINKI_CA_DIR/private/finki-ca.key.pem 4096
chmod 400 $FINKI_CA_DIR/private/finki-ca.key.pem

openssl req -config $FINKI_CA_DIR/openssl.cnf \
    -key $FINKI_CA_DIR/private/finki-ca.key.pem \
    -new -x509 -days 3650 -sha256 -extensions v3_ca \
    -out $FINKI_CA_DIR/certs/finki-ca.cert.pem \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=FINKI Root CA/CN=FINKI Root CA/emailAddress=root@finki.ukim.mk"

chmod 444 $FINKI_CA_DIR/certs/finki-ca.cert.pem

echo -e "${GREEN}✓ FINKI Root CA created${NC}"
openssl x509 -noout -text -in $FINKI_CA_DIR/certs/finki-ca.cert.pem | grep -E "Subject:|Issuer:|Not Before|Not After"

# ============================================
# Step 3: Generate IB Intermediate CA
# ============================================
echo -e "\n${YELLOW}[3/7] Generating IB Intermediate CA...${NC}"

openssl genrsa -out $IB_CA_DIR/private/ib-ca.key.pem 2048
chmod 400 $IB_CA_DIR/private/ib-ca.key.pem

openssl req -config $IB_CA_DIR/openssl.cnf -new -sha256 \
    -key $IB_CA_DIR/private/ib-ca.key.pem \
    -out $IB_CA_DIR/csr/ib-ca.csr.pem \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=IB Department/CN=IB Intermediate CA/emailAddress=ib@finki.ukim.mk"

# Sign IB CA with FINKI Root CA
mkdir -p $IB_CA_DIR/csr
openssl req -config $IB_CA_DIR/openssl.cnf -new -sha256 \
    -key $IB_CA_DIR/private/ib-ca.key.pem \
    -out $IB_CA_DIR/csr/ib-ca.csr.pem \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=IB Department/CN=IB Intermediate CA/emailAddress=ib@finki.ukim.mk"

openssl ca -config $FINKI_CA_DIR/openssl.cnf -extensions v3_intermediate_ca \
    -days 1825 -notext -md sha256 \
    -in $IB_CA_DIR/csr/ib-ca.csr.pem \
    -out $IB_CA_DIR/certs/ib-ca.cert.pem \
    -batch

chmod 444 $IB_CA_DIR/certs/ib-ca.cert.pem

echo -e "${GREEN}✓ IB Intermediate CA created${NC}"
openssl x509 -noout -text -in $IB_CA_DIR/certs/ib-ca.cert.pem | grep -E "Subject:|Issuer:|Not Before|Not After"

# Create IB CA certificate chain
cat $IB_CA_DIR/certs/ib-ca.cert.pem \
    $FINKI_CA_DIR/certs/finki-ca.cert.pem > $IB_CA_DIR/certs/ib-ca-chain.cert.pem

chmod 444 $IB_CA_DIR/certs/ib-ca-chain.cert.pem

# ============================================
# Step 4: Generate Lab CA
# ============================================
echo -e "\n${YELLOW}[4/7] Generating Lab CA...${NC}"

openssl genrsa -out $LAB_CA_DIR/private/lab-ca.key.pem 2048
chmod 400 $LAB_CA_DIR/private/lab-ca.key.pem

mkdir -p $LAB_CA_DIR/csr
openssl req -config $LAB_CA_DIR/openssl.cnf -new -sha256 \
    -key $LAB_CA_DIR/private/lab-ca.key.pem \
    -out $LAB_CA_DIR/csr/lab-ca.csr.pem \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=Lab Infrastructure/CN=Lab CA/emailAddress=lab@finki.ukim.mk"

# Sign Lab CA with IB CA
openssl ca -config $IB_CA_DIR/openssl.cnf -extensions v3_intermediate_ca \
    -days 1095 -notext -md sha256 \
    -in $LAB_CA_DIR/csr/lab-ca.csr.pem \
    -out $LAB_CA_DIR/certs/lab-ca.cert.pem \
    -batch

chmod 444 $LAB_CA_DIR/certs/lab-ca.cert.pem

echo -e "${GREEN}✓ Lab CA created${NC}"
openssl x509 -noout -text -in $LAB_CA_DIR/certs/lab-ca.cert.pem | grep -E "Subject:|Issuer:|Not Before|Not After"

# Create Lab CA certificate chain
cat $LAB_CA_DIR/certs/lab-ca.cert.pem \
    $IB_CA_DIR/certs/ib-ca.cert.pem \
    $FINKI_CA_DIR/certs/finki-ca.cert.pem > $LAB_CA_DIR/certs/lab-ca-chain.cert.pem

chmod 444 $LAB_CA_DIR/certs/lab-ca-chain.cert.pem

# ============================================
# Step 5: Generate Server Certificate
# ============================================
echo -e "\n${YELLOW}[5/7] Generating Server Certificate...${NC}"

openssl genrsa -out $PRIVATE_DIR/server.key.pem 2048
chmod 400 $PRIVATE_DIR/server.key.pem

openssl req -config $LAB_CA_DIR/openssl.cnf -new -sha256 \
    -key $PRIVATE_DIR/server.key.pem \
    -out $CERTS_DIR/server.csr.pem \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=Student $STUDENT_INDEX/CN=localhost/emailAddress=server@finki.ukim.mk"

openssl ca -config $LAB_CA_DIR/openssl.cnf -extensions server_cert \
    -days 365 -notext -md sha256 \
    -in $CERTS_DIR/server.csr.pem \
    -out $CERTS_DIR/server.cert.pem \
    -batch

chmod 444 $CERTS_DIR/server.cert.pem

echo -e "${GREEN}✓ Server certificate created${NC}"
openssl x509 -noout -text -in $CERTS_DIR/server.cert.pem | grep -E "Subject:|Issuer:|Not Before|Not After|DNS:"

# Create server certificate chain
cat $CERTS_DIR/server.cert.pem \
    $LAB_CA_DIR/certs/lab-ca-chain.cert.pem > $CERTS_DIR/server-chain.cert.pem

# Create PFX file for server (for Windows/IIS)
openssl pkcs12 -export -out $CERTS_DIR/server.pfx \
    -inkey $PRIVATE_DIR/server.key.pem \
    -in $CERTS_DIR/server.cert.pem \
    -certfile $LAB_CA_DIR/certs/lab-ca-chain.cert.pem \
    -passout pass:password123

# ============================================
# Step 6: Generate Client Certificate
# ============================================
echo -e "\n${YELLOW}[6/7] Generating Client Certificate (Student $STUDENT_INDEX)...${NC}"

openssl genrsa -out $PRIVATE_DIR/client-$STUDENT_INDEX.key.pem 2048
chmod 400 $PRIVATE_DIR/client-$STUDENT_INDEX.key.pem

openssl req -config $LAB_CA_DIR/openssl.cnf -new -sha256 \
    -key $PRIVATE_DIR/client-$STUDENT_INDEX.key.pem \
    -out $CERTS_DIR/client-$STUDENT_INDEX.csr.pem \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=Student/CN=student$STUDENT_INDEX@students.finki.ukim.mk/emailAddress=student$STUDENT_INDEX@students.finki.ukim.mk"

openssl ca -config $LAB_CA_DIR/openssl.cnf -extensions usr_cert \
    -days 365 -notext -md sha256 \
    -in $CERTS_DIR/client-$STUDENT_INDEX.csr.pem \
    -out $CERTS_DIR/client-$STUDENT_INDEX.cert.pem \
    -batch

chmod 444 $CERTS_DIR/client-$STUDENT_INDEX.cert.pem

echo -e "${GREEN}✓ Client certificate created${NC}"
openssl x509 -noout -text -in $CERTS_DIR/client-$STUDENT_INDEX.cert.pem | grep -E "Subject:|Issuer:|Not Before|Not After"

# Create client PKCS#12 file (for browser import)
openssl pkcs12 -export -out $CERTS_DIR/client-$STUDENT_INDEX.p12 \
    -inkey $PRIVATE_DIR/client-$STUDENT_INDEX.key.pem \
    -in $CERTS_DIR/client-$STUDENT_INDEX.cert.pem \
    -certfile $LAB_CA_DIR/certs/lab-ca-chain.cert.pem \
    -passout pass:$STUDENT_INDEX

echo -e "${GREEN}✓ Client PKCS#12 file created (password: $STUDENT_INDEX)${NC}"

# ============================================
# Step 7: Verify Certificate Chain
# ============================================
echo -e "\n${YELLOW}[7/7] Verifying certificate chain...${NC}"

echo -e "\nVerifying IB CA against FINKI Root CA:"
openssl verify -CAfile $FINKI_CA_DIR/certs/finki-ca.cert.pem \
    $IB_CA_DIR/certs/ib-ca.cert.pem

echo -e "\nVerifying Lab CA against IB CA chain:"
openssl verify -CAfile $IB_CA_DIR/certs/ib-ca-chain.cert.pem \
    $LAB_CA_DIR/certs/lab-ca.cert.pem

echo -e "\nVerifying Server Certificate against Lab CA chain:"
openssl verify -CAfile $LAB_CA_DIR/certs/lab-ca-chain.cert.pem \
    $CERTS_DIR/server.cert.pem

echo -e "\nVerifying Client Certificate against Lab CA chain:"
openssl verify -CAfile $LAB_CA_DIR/certs/lab-ca-chain.cert.pem \
    $CERTS_DIR/client-$STUDENT_INDEX.cert.pem

# ============================================
# Summary
# ============================================
echo -e "\n${GREEN}======================================${NC}"
echo -e "${GREEN}PKI Setup Complete!${NC}"
echo -e "${GREEN}======================================${NC}"
echo -e "\n${YELLOW}Generated Certificates:${NC}"
echo -e "  Root CA: $FINKI_CA_DIR/certs/finki-ca.cert.pem"
echo -e "  IB CA: $IB_CA_DIR/certs/ib-ca.cert.pem"
echo -e "  Lab CA: $LAB_CA_DIR/certs/lab-ca.cert.pem"
echo -e "  Server: $CERTS_DIR/server.cert.pem"
echo -e "  Server PFX: $CERTS_DIR/server.pfx (password: password123)"
echo -e "  Client: $CERTS_DIR/client-$STUDENT_INDEX.cert.pem"
echo -e "  Client P12: $CERTS_DIR/client-$STUDENT_INDEX.p12 (password: $STUDENT_INDEX)"

echo -e "\n${YELLOW}Next Steps:${NC}"
echo -e "  1. Import Root CA to your system trust store:"
echo -e "     ${GREEN}sudo security add-trusted-cert -d -r trustRoot -k /Library/Keychains/System.keychain $FINKI_CA_DIR/certs/finki-ca.cert.pem${NC}"
echo -e "  2. Import client certificate to your browser:"
echo -e "     ${GREEN}Open $CERTS_DIR/client-$STUDENT_INDEX.p12 (password: $STUDENT_INDEX)${NC}"
echo -e "  3. Configure your web application to use HTTPS with the server certificate"
echo -e "  4. Run: ${GREEN}./configure-dotnet-https.sh${NC}"

echo -e "\n${GREEN}All certificates are ready!${NC}"

