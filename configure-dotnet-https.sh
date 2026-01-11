#!/bin/bash

# Configure .NET Application for HTTPS with PKI Certificates

set -e

RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo -e "${GREEN}======================================${NC}"
echo -e "${GREEN}.NET HTTPS Configuration${NC}"
echo -e "${GREEN}======================================${NC}"

# Check if certificates exist
if [ ! -f "./pki/certs/server.cert.pem" ]; then
    echo -e "${RED}Error: Server certificate not found. Please run ./setup-pki.sh first${NC}"
    exit 1
fi

# Create certificate directory for .NET
CERT_DIR="./certificates"
mkdir -p $CERT_DIR

echo -e "\n${YELLOW}[1/3] Converting certificates for .NET...${NC}"

# Copy server certificate and key
cp ./pki/certs/server.cert.pem $CERT_DIR/
cp ./pki/private/server.key.pem $CERT_DIR/
cp ./pki/certs/server-chain.cert.pem $CERT_DIR/
cp ./pki/certs/server.pfx $CERT_DIR/

# Copy CA certificates
cp ./pki/finki-ca/certs/finki-ca.cert.pem $CERT_DIR/
cp ./pki/ib-ca/certs/ib-ca.cert.pem $CERT_DIR/
cp ./pki/lab-ca/certs/lab-ca.cert.pem $CERT_DIR/
cp ./pki/lab-ca/certs/lab-ca-chain.cert.pem $CERT_DIR/

echo -e "${GREEN}✓ Certificates copied${NC}"

echo -e "\n${YELLOW}[2/3] Updating appsettings.json...${NC}"

# Backup original appsettings
cp appsettings.json appsettings.json.backup

# Read current appsettings.json and add Kestrel configuration
cat > appsettings.json << 'EOF'
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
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
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=LoginSystem.db"
  }
}
EOF

echo -e "${GREEN}✓ appsettings.json updated${NC}"

echo -e "\n${YELLOW}[3/3] Trust the Root CA certificate...${NC}"

if [[ "$OSTYPE" == "darwin"* ]]; then
    echo -e "${YELLOW}On macOS, run the following command to trust the Root CA:${NC}"
    echo -e "${GREEN}sudo security add-trusted-cert -d -r trustRoot -k /Library/Keychains/System.keychain ./pki/finki-ca/certs/finki-ca.cert.pem${NC}"
    echo ""
    read -p "Do you want to run this command now? (y/n) " -n 1 -r
    echo
    if [[ $REPLY =~ ^[Yy]$ ]]; then
        sudo security add-trusted-cert -d -r trustRoot -k /Library/Keychains/System.keychain ./pki/finki-ca/certs/finki-ca.cert.pem
        echo -e "${GREEN}✓ Root CA certificate trusted${NC}"
    fi
elif [[ "$OSTYPE" == "linux-gnu"* ]]; then
    echo -e "${YELLOW}On Linux, run the following commands to trust the Root CA:${NC}"
    echo -e "${GREEN}sudo cp ./pki/finki-ca/certs/finki-ca.cert.pem /usr/local/share/ca-certificates/finki-ca.crt${NC}"
    echo -e "${GREEN}sudo update-ca-certificates${NC}"
elif [[ "$OSTYPE" == "msys" || "$OSTYPE" == "win32" ]]; then
    echo -e "${YELLOW}On Windows, import the Root CA certificate:${NC}"
    echo -e "${GREEN}certutil -addstore -f \"ROOT\" ./pki/finki-ca/certs/finki-ca.cert.pem${NC}"
fi

echo -e "\n${GREEN}======================================${NC}"
echo -e "${GREEN}Configuration Complete!${NC}"
echo -e "${GREEN}======================================${NC}"

echo -e "\n${YELLOW}To start your application with HTTPS:${NC}"
echo -e "  ${GREEN}dotnet run${NC}"
echo -e "\n${YELLOW}Your application will be available at:${NC}"
echo -e "  HTTP:  ${GREEN}http://localhost:5000${NC}"
echo -e "  HTTPS: ${GREEN}https://localhost:5001${NC}"

echo -e "\n${YELLOW}To verify HTTPS is working:${NC}"
echo -e "  ${GREEN}curl --cacert ./certificates/finki-ca.cert.pem https://localhost:5001${NC}"

echo -e "\n${YELLOW}Certificate files location:${NC}"
echo -e "  Server Certificate: ${GREEN}./certificates/server.cert.pem${NC}"
echo -e "  Server Private Key: ${GREEN}./certificates/server.key.pem${NC}"
echo -e "  Certificate Chain:  ${GREEN}./certificates/server-chain.cert.pem${NC}"
echo -e "  PFX File:          ${GREEN}./certificates/server.pfx${NC}"

echo -e "\n${GREEN}Done!${NC}"

