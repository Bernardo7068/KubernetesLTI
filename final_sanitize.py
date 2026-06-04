import re
import os

def clean_field(content, field_name):
    pattern = rf'({field_name}:\s*)([\s\S]+?)(?=\n\s*\w+:|\n\s*-|\n\s*$)'
    match = re.search(pattern, content)
    if match:
        prefix = match.group(1)
        value = match.group(2)
        # Keep only valid Base64 chars
        clean_val = re.sub(r'[^A-Za-z0-9+/=]', '', value)
        return content.replace(value, clean_val + '\n')
    return content

file_path = r'KubernetesLTI.Core\kubeconfig.yaml'

with open(file_path, 'r', encoding='utf-8', errors='ignore') as f:
    content = f.read()

content = clean_field(content, 'certificate-authority-data')
content = clean_field(content, 'client-certificate-data')
content = clean_field(content, 'client-key-data')

# Ensure indentation is correct (at least 4 spaces for the data fields)
content = content.replace('certificate-authority-data: ', '    certificate-authority-data: ')
content = content.replace('client-certificate-data: ', '    client-certificate-data: ')
content = content.replace('client-key-data: ', '    client-key-data: ')

# Fix accidental double indentation if it happened
content = content.replace('        certificate-authority-data:', '    certificate-authority-data:')
content = content.replace('        client-certificate-data:', '    client-certificate-data:')
content = content.replace('        client-key-data:', '    client-key-data:')

with open(file_path, 'w', encoding='utf-8') as f:
    f.write(content)

print("Final sanitization complete.")
