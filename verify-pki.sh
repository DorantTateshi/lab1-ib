#!/bin/bash

# Verification script for PKI infrastructure

set -e

GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo -e "${GREEN}======================================${NC}"
echo -e "${GREEN}PKI Infrastructure Verification${NC}"
echo -e "${GREEN}======================================${NC}"

ERRORS=0

# Check if PKI directory exists
if [ ! -d "./pki" ]; then
    echo -e "${RED}✗ PKI directory not found. Please run ./setup-pki.sh first${NC}"
    exit 1
fi

echo -e "\n${YELLOW}[1/6] Checking FINKI Root CA...${NC}"
if [ -f "./pki/finki-ca/certs/finki-ca.cert.pem" ]; then
    echo -e "${GREEN}✓ FINKI Root CA certificate exists${NC}"
    openssl x509 -in ./pki/finki-ca/certs/finki-ca.cert.pem -noout -text | grep -E "Subject:|Issuer:|Not Before|Not After"
    
    # Verify it's self-signed
    if openssl verify -CAfile ./pki/finki-ca/certs/finki-ca.cert.pem ./pki/finki-ca/certs/finki-ca.cert.pem > /dev/null 2>&1; then
        echo -e "${GREEN}✓ FINKI Root CA is self-signed (valid)${NC}"
    else
        echo -e "${RED}✗ FINKI Root CA verification failed${NC}"
        ((ERRORS++))
    fi
else
    echo -e "${RED}✗ FINKI Root CA certificate not found${NC}"
    ((ERRORS++))
fi

echo -e "\n${YELLOW}[2/6] Checking IB Intermediate CA...${NC}"
if [ -f "./pki/ib-ca/certs/ib-ca.cert.pem" ]; then
    echo -e "${GREEN}✓ IB Intermediate CA certificate exists${NC}"
    openssl x509 -in ./pki/ib-ca/certs/ib-ca.cert.pem -noout -text | grep -E "Subject:|Issuer:|Not Before|Not After"
    
    # Verify it's signed by FINKI CA
    if openssl verify -CAfile ./pki/finki-ca/certs/finki-ca.cert.pem ./pki/ib-ca/certs/ib-ca.cert.pem > /dev/null 2>&1; then
        echo -e "${GREEN}✓ IB CA is signed by FINKI Root CA (valid)${NC}"
    else
        echo -e "${RED}✗ IB CA verification failed${NC}"
        ((ERRORS++))
    fi
else
    echo -e "${RED}✗ IB Intermediate CA certificate not found${NC}"
    ((ERRORS++))
fi

echo -e "\n${YELLOW}[3/6] Checking Lab CA...${NC}"
if [ -f "./pki/lab-ca/certs/lab-ca.cert.pem" ]; then
    echo -e "${GREEN}✓ Lab CA certificate exists${NC}"
    openssl x509 -in ./pki/lab-ca/certs/lab-ca.cert.pem -noout -text | grep -E "Subject:|Issuer:|Not Before|Not After"
    
    # Verify it's signed by IB CA
    if openssl verify -CAfile ./pki/ib-ca/certs/ib-ca-chain.cert.pem ./pki/lab-ca/certs/lab-ca.cert.pem > /dev/null 2>&1; then
        echo -e "${GREEN}✓ Lab CA is signed by IB CA (valid)${NC}"
    else
        echo -e "${RED}✗ Lab CA verification failed${NC}"
        ((ERRORS++))
    fi
else
    echo -e "${RED}✗ Lab CA certificate not found${NC}"
    ((ERRORS++))
fi

echo -e "\n${YELLOW}[4/6] Checking Server Certificate...${NC}"
if [ -f "./pki/certs/server.cert.pem" ]; then
    echo -e "${GREEN}✓ Server certificate exists${NC}"
    openssl x509 -in ./pki/certs/server.cert.pem -noout -text | grep -E "Subject:|Issuer:|Not Before|Not After|DNS:"
    
    # Verify it's signed by Lab CA
    if openssl verify -CAfile ./pki/lab-ca/certs/lab-ca-chain.cert.pem ./pki/certs/server.cert.pem > /dev/null 2>&1; then
        echo -e "${GREEN}✓ Server certificate is signed by Lab CA (valid)${NC}"
    else
        echo -e "${RED}✗ Server certificate verification failed${NC}"
        ((ERRORS++))
    fi
    
    # Check if PFX exists
    if [ -f "./pki/certs/server.pfx" ]; then
        echo -e "${GREEN}✓ Server PFX file exists${NC}"
    else
        echo -e "${RED}✗ Server PFX file not found${NC}"
        ((ERRORS++))
    fi
else
    echo -e "${RED}✗ Server certificate not found${NC}"
    ((ERRORS++))
fi

echo -e "\n${YELLOW}[5/6] Checking Client Certificate(s)...${NC}"
CLIENT_CERTS=$(find ./pki/certs -name "client-*.cert.pem" 2>/dev/null | wc -l)
if [ $CLIENT_CERTS -gt 0 ]; then
    echo -e "${GREEN}✓ Found $CLIENT_CERTS client certificate(s)${NC}"
    
    for cert in ./pki/certs/client-*.cert.pem; do
        echo -e "\n  Checking $(basename $cert):"
        openssl x509 -in "$cert" -noout -text | grep -E "Subject:|Issuer:|Not Before|Not After"
        
        # Verify it's signed by Lab CA
        if openssl verify -CAfile ./pki/lab-ca/certs/lab-ca-chain.cert.pem "$cert" > /dev/null 2>&1; then
            echo -e "  ${GREEN}✓ Client certificate is signed by Lab CA (valid)${NC}"
        else
            echo -e "  ${RED}✗ Client certificate verification failed${NC}"
            ((ERRORS++))
        fi
        
        # Check corresponding P12 file
        P12_FILE="${cert%.cert.pem}.p12"
        if [ -f "$P12_FILE" ]; then
            echo -e "  ${GREEN}✓ P12 file exists${NC}"
        else
            echo -e "  ${RED}✗ P12 file not found${NC}"
            ((ERRORS++))
        fi
    done
else
    echo -e "${RED}✗ No client certificates found${NC}"
    ((ERRORS++))
fi

echo -e "\n${YELLOW}[6/6] Checking Certificate Chain Integrity...${NC}"

# Verify complete chain
if [ -f "./pki/lab-ca/certs/lab-ca-chain.cert.pem" ]; then
    echo -e "${GREEN}✓ Certificate chain file exists${NC}"
    
    # Count certificates in chain
    CHAIN_COUNT=$(grep -c "BEGIN CERTIFICATE" ./pki/lab-ca/certs/lab-ca-chain.cert.pem)
    echo -e "  Chain contains ${GREEN}$CHAIN_COUNT${NC} certificates"
    
    if [ $CHAIN_COUNT -eq 3 ]; then
        echo -e "${GREEN}✓ Complete chain: Lab CA -> IB CA -> FINKI CA${NC}"
    else
        echo -e "${YELLOW}⚠ Chain might be incomplete (expected 3 certificates)${NC}"
    fi
else
    echo -e "${RED}✗ Certificate chain file not found${NC}"
    ((ERRORS++))
fi

# Summary
echo -e "\n${GREEN}======================================${NC}"
if [ $ERRORS -eq 0 ]; then
    echo -e "${GREEN}✓ All verifications passed!${NC}"
    echo -e "${GREEN}PKI infrastructure is correctly set up${NC}"
else
    echo -e "${RED}✗ Found $ERRORS error(s)${NC}"
    echo -e "${YELLOW}Please review the errors above${NC}"
    exit 1
fi
echo -e "${GREEN}======================================${NC}"

# Additional information
echo -e "\n${YELLOW}PKI Hierarchy:${NC}"
echo -e "  FINKI Root CA (самопотпишан)"
echo -e "    └── IB Intermediate CA"
echo -e "        └── Lab CA"
echo -e "            ├── Server Certificate (localhost)"
echo -e "            └── Client Certificate(s)"

echo -e "\n${YELLOW}Next Steps:${NC}"
echo -e "  1. Trust the Root CA certificate on your system"
echo -e "  2. Configure your web application: ${GREEN}./configure-dotnet-https.sh${NC}"
echo -e "  3. Import client certificate to your browser"
echo -e "  4. Start your application: ${GREEN}dotnet run${NC}"

exit 0

