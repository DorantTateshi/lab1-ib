#!/bin/bash

# Test HTTPS configuration

GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo -e "${GREEN}======================================${NC}"
echo -e "${GREEN}HTTPS Configuration Test${NC}"
echo -e "${GREEN}======================================${NC}"

# Check if certificates exist
if [ ! -f "./pki/finki-ca/certs/finki-ca.cert.pem" ]; then
    echo -e "${RED}Error: Root CA certificate not found${NC}"
    echo -e "${YELLOW}Please run ./setup-pki.sh first${NC}"
    exit 1
fi

echo -e "\n${YELLOW}Testing HTTPS connection to localhost:5001...${NC}"

# Check if port is open
if lsof -Pi :5001 -sTCP:LISTEN -t >/dev/null 2>&1; then
    echo -e "${GREEN}✓ Port 5001 is open${NC}"
    
    # Test HTTPS connection
    echo -e "\n${YELLOW}Testing HTTPS with our CA certificate:${NC}"
    if curl --cacert ./pki/finki-ca/certs/finki-ca.cert.pem \
         -s -o /dev/null -w "HTTP Status: %{http_code}\n" \
         https://localhost:5001 2>/dev/null; then
        echo -e "${GREEN}✓ HTTPS connection successful!${NC}"
    else
        echo -e "${RED}✗ HTTPS connection failed${NC}"
        echo -e "${YELLOW}Make sure the application is running with the correct certificate${NC}"
    fi
    
    # Show certificate details
    echo -e "\n${YELLOW}Server certificate details:${NC}"
    echo | openssl s_client -showcerts -servername localhost \
        -connect localhost:5001 2>/dev/null | \
        openssl x509 -inform pem -noout -text | \
        grep -E "Subject:|Issuer:|Not Before|Not After|DNS:"
    
else
    echo -e "${YELLOW}⚠ Port 5001 is not open${NC}"
    echo -e "${YELLOW}Start your application with: ${GREEN}dotnet run${NC}"
    exit 1
fi

echo -e "\n${YELLOW}Testing HTTP connection to localhost:5000...${NC}"
if lsof -Pi :5000 -sTCP:LISTEN -t >/dev/null 2>&1; then
    echo -e "${GREEN}✓ Port 5000 is open${NC}"
    
    if curl -s -o /dev/null -w "HTTP Status: %{http_code}\n" \
         http://localhost:5000 2>/dev/null; then
        echo -e "${GREEN}✓ HTTP connection successful!${NC}"
    fi
else
    echo -e "${YELLOW}⚠ Port 5000 is not open${NC}"
fi

echo -e "\n${GREEN}======================================${NC}"
echo -e "${GREEN}Test Complete!${NC}"
echo -e "${GREEN}======================================${NC}"

echo -e "\n${YELLOW}To view your application:${NC}"
echo -e "  HTTP:  ${GREEN}http://localhost:5000${NC}"
echo -e "  HTTPS: ${GREEN}https://localhost:5001${NC}"

echo -e "\n${YELLOW}Browser certificate warnings?${NC}"
echo -e "  Make sure you've trusted the Root CA certificate:"
echo -e "  ${GREEN}sudo security add-trusted-cert -d -r trustRoot -k /Library/Keychains/System.keychain pki/finki-ca/certs/finki-ca.cert.pem${NC}"

