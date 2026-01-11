#!/bin/bash

# Simplified PKI Infrastructure Setup Script (50 points version)
# This script creates a simplified PKI hierarchy:
# FINKI CA (Root) -> IB CA (Intermediate) -> Server/Client Certificates

set -e

GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo -e "${GREEN}======================================${NC}"
echo -e "${GREEN}Simplified PKI Infrastructure Setup${NC}"
echo -e "${GREEN}(50 Points Version)${NC}"
echo -e "${GREEN}======================================${NC}"

# Prompt for student index
read -p "Enter your student index (e.g., 123456): " STUDENT_INDEX
if [ -z "$STUDENT_INDEX" ]; then
    echo -e "${RED}Error: Student index is required${NC}"
    exit 1
fi

# Set variables
PKI_DIR="./pki-simple"
FINKI_CA_DIR="$PKI_DIR/finki-ca"
IB_CA_DIR="$PKI_DIR/ib-ca"
CERTS_DIR="$PKI_DIR/certs"
PRIVATE_DIR="$PKI_DIR/private"

# Create directory structure
echo -e "\n${YELLOW}[1/5] Creating directory structure...${NC}"
mkdir -p $FINKI_CA_DIR/{certs,crl,newcerts,private}
mkdir -p $IB_CA_DIR/{certs,crl,newcerts,private}
mkdir -p $CERTS_DIR
mkdir -p $PRIVATE_DIR

# Initialize database files
touch $FINKI_CA_DIR/index.txt
touch $IB_CA_DIR/index.txt

echo 1000 > $FINKI_CA_DIR/serial
echo 1000 > $IB_CA_DIR/serial

chmod 700 $FINKI_CA_DIR/private $IB_CA_DIR/private $PRIVATE_DIR

# Copy OpenSSL configurations
cp pki/finki-ca/openssl.cnf $FINKI_CA_DIR/
cp pki/ib-ca/openssl.cnf $IB_CA_DIR/

# Update config paths for simple PKI
sed -i '' 's|./pki/finki-ca|./pki-simple/finki-ca|g' $FINKI_CA_DIR/openssl.cnf
sed -i '' 's|./pki/ib-ca|./pki-simple/ib-ca|g' $IB_CA_DIR/openssl.cnf

echo -e "${GREEN}✓ Directory structure created${NC}"

# ============================================
# Step 2: Generate FINKI Root CA
# ============================================
echo -e "\n${YELLOW}[2/5] Generating FINKI Root CA (self-signed)...${NC}"

openssl genrsa -out $FINKI_CA_DIR/private/finki-ca.key.pem 4096
chmod 400 $FINKI_CA_DIR/private/finki-ca.key.pem

openssl req -config $FINKI_CA_DIR/openssl.cnf \
    -key $FINKI_CA_DIR/private/finki-ca.key.pem \
    -new -x509 -days 3650 -sha256 -extensions v3_ca \
    -out $FINKI_CA_DIR/certs/finki-ca.cert.pem \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=FINKI Root CA/CN=FINKI Root CA/emailAddress=root@finki.ukim.mk"

chmod 444 $FINKI_CA_DIR/certs/finki-ca.cert.pem

echo -e "${GREEN}✓ FINKI Root CA created${NC}"

# ============================================
# Step 3: Generate IB Intermediate CA
# ============================================
echo -e "\n${YELLOW}[3/5] Generating IB Intermediate CA...${NC}"

openssl genrsa -out $IB_CA_DIR/private/ib-ca.key.pem 2048
chmod 400 $IB_CA_DIR/private/ib-ca.key.pem

mkdir -p $IB_CA_DIR/csr
openssl req -config $IB_CA_DIR/openssl.cnf -new -sha256 \
    -key $IB_CA_DIR/private/ib-ca.key.pem \
    -out $IB_CA_DIR/csr/ib-ca.csr.pem \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=IB Department/CN=IB Intermediate CA/emailAddress=ib@finki.ukim.mk"

# Sign IB CA with FINKI Root CA
openssl ca -config $FINKI_CA_DIR/openssl.cnf -extensions v3_intermediate_ca \
    -days 1825 -notext -md sha256 \
    -in $IB_CA_DIR/csr/ib-ca.csr.pem \
    -out $IB_CA_DIR/certs/ib-ca.cert.pem \
    -batch

chmod 444 $IB_CA_DIR/certs/ib-ca.cert.pem

echo -e "${GREEN}✓ IB Intermediate CA created${NC}"

# Create IB CA certificate chain
cat $IB_CA_DIR/certs/ib-ca.cert.pem \
    $FINKI_CA_DIR/certs/finki-ca.cert.pem > $IB_CA_DIR/certs/ib-ca-chain.cert.pem

# ============================================
# Step 4: Generate Server Certificate
# ============================================
echo -e "\n${YELLOW}[4/5] Generating Server Certificate...${NC}"

# Create temporary config for server cert with SANs
cat > $IB_CA_DIR/openssl-server.cnf << EOF
[ req ]
default_bits        = 2048
distinguished_name  = req_distinguished_name
req_extensions      = v3_req

[ req_distinguished_name ]
countryName                     = Country Name
stateOrProvinceName             = State or Province Name
localityName                    = Locality Name
organizationName                = Organization Name
organizationalUnitName          = Organizational Unit Name
commonName                      = Common Name
emailAddress                    = Email Address

[ v3_req ]
basicConstraints = CA:FALSE
keyUsage = nonRepudiation, digitalSignature, keyEncipherment
subjectAltName = @alt_names

[ alt_names ]
DNS.1 = localhost
IP.1 = 127.0.0.1
EOF

openssl genrsa -out $PRIVATE_DIR/server.key.pem 2048
chmod 400 $PRIVATE_DIR/server.key.pem

openssl req -config $IB_CA_DIR/openssl-server.cnf -new -sha256 \
    -key $PRIVATE_DIR/server.key.pem \
    -out $CERTS_DIR/server.csr.pem \
    -reqexts v3_req \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=Student $STUDENT_INDEX/CN=localhost"

openssl ca -config $IB_CA_DIR/openssl.cnf -extensions server_cert \
    -days 365 -notext -md sha256 \
    -in $CERTS_DIR/server.csr.pem \
    -out $CERTS_DIR/server.cert.pem \
    -batch

chmod 444 $CERTS_DIR/server.cert.pem
echo -e "${GREEN}✓ Server certificate created${NC}"

# Create server certificate chain
cat $CERTS_DIR/server.cert.pem \
    $IB_CA_DIR/certs/ib-ca-chain.cert.pem > $CERTS_DIR/server-chain.cert.pem

# Create PFX file
openssl pkcs12 -export -out $CERTS_DIR/server.pfx \
    -inkey $PRIVATE_DIR/server.key.pem \
    -in $CERTS_DIR/server.cert.pem \
    -certfile $IB_CA_DIR/certs/ib-ca-chain.cert.pem \
    -passout pass:password123

# ============================================
# Step 5: Generate Client Certificate
# ============================================
echo -e "\n${YELLOW}[5/5] Generating Client Certificate (Student $STUDENT_INDEX)...${NC}"

openssl genrsa -out $PRIVATE_DIR/client-$STUDENT_INDEX.key.pem 2048
chmod 400 $PRIVATE_DIR/client-$STUDENT_INDEX.key.pem

openssl req -config $IB_CA_DIR/openssl.cnf -new -sha256 \
    -key $PRIVATE_DIR/client-$STUDENT_INDEX.key.pem \
    -out $CERTS_DIR/client-$STUDENT_INDEX.csr.pem \
    -subj "/C=MK/ST=Skopje/L=Skopje/O=FINKI UKIM/OU=Student/CN=student$STUDENT_INDEX@students.finki.ukim.mk"

openssl ca -config $IB_CA_DIR/openssl.cnf -extensions usr_cert \
    -days 365 -notext -md sha256 \
    -in $CERTS_DIR/client-$STUDENT_INDEX.csr.pem \
    -out $CERTS_DIR/client-$STUDENT_INDEX.cert.pem \
    -batch

chmod 444 $CERTS_DIR/client-$STUDENT_INDEX.cert.pem
echo -e "${GREEN}✓ Client certificate created${NC}"

# Create client PKCS#12 file
openssl pkcs12 -export -out $CERTS_DIR/client-$STUDENT_INDEX.p12 \
    -inkey $PRIVATE_DIR/client-$STUDENT_INDEX.key.pem \
    -in $CERTS_DIR/client-$STUDENT_INDEX.cert.pem \
    -certfile $IB_CA_DIR/certs/ib-ca-chain.cert.pem \
    -passout pass:$STUDENT_INDEX

echo -e "${GREEN}✓ Client PKCS#12 file created (password: $STUDENT_INDEX)${NC}"

# ============================================
# Verify Certificate Chain
# ============================================
echo -e "\n${YELLOW}Verifying certificate chain...${NC}"

echo "Verifying IB CA:"
openssl verify -CAfile $FINKI_CA_DIR/certs/finki-ca.cert.pem $IB_CA_DIR/certs/ib-ca.cert.pem

echo "Verifying Server Certificate:"
openssl verify -CAfile $IB_CA_DIR/certs/ib-ca-chain.cert.pem $CERTS_DIR/server.cert.pem

echo "Verifying Client Certificate:"
openssl verify -CAfile $IB_CA_DIR/certs/ib-ca-chain.cert.pem $CERTS_DIR/client-$STUDENT_INDEX.cert.pem

# ============================================
# Summary
# ============================================
echo -e "\n${GREEN}======================================${NC}"
echo -e "${GREEN}Simplified PKI Setup Complete!${NC}"
echo -e "${GREEN}======================================${NC}"
echo -e "\n${YELLOW}PKI Hierarchy:${NC}"
echo -e "  FINKI Root CA (самопотпишан)"
echo -e "    └── IB Intermediate CA"
echo -e "        ├── Server Certificate (localhost)"
echo -e "        └── Client Certificate (student$STUDENT_INDEX)"

echo -e "\n${YELLOW}Generated Certificates:${NC}"
echo -e "  Root CA: $FINKI_CA_DIR/certs/finki-ca.cert.pem"
echo -e "  IB CA: $IB_CA_DIR/certs/ib-ca.cert.pem"
echo -e "  Server: $CERTS_DIR/server.cert.pem"
echo -e "  Client: $CERTS_DIR/client-$STUDENT_INDEX.p12"

echo -e "\n${YELLOW}Next Steps:${NC}"
echo -e "  1. Import Root CA to system trust store"
echo -e "  2. Import client certificate ($CERTS_DIR/client-$STUDENT_INDEX.p12) to browser"
echo -e "     Password: ${GREEN}$STUDENT_INDEX${NC}"

echo -e "\n${GREEN}Done!${NC}"

