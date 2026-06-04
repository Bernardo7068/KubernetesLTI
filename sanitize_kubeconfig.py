import re
import os

def sanitize_base64(s):
    # Remove any character that is not valid Base64 [A-Za-z0-9+/=]
    return re.sub(r'[^A-Za-z0-9+/=]', '', s)

file_path = r'KubernetesLTI.Core\kubeconfig.yaml'

if not os.path.exists(file_path):
    print(f"File not found: {file_path}")
    exit(1)

with open(file_path, 'r', encoding='utf-8', errors='ignore') as f:
    content = f.read()

# Define the fields to sanitize
fields = ['certificate-authority-data', 'client-certificate-data', 'client-key-data']

new_content = content
for field in fields:
    # Regex to find the field and its multi-line value until the next field or end of block
    # This is a bit tricky since the current YAML is technically broken
    pattern = rf'({field}:\s*)([\s\S]+?)(?=\n\s*\w+:|\n\s*-|\n\s*$)'
    
    match = re.search(pattern, content)
    if match:
        prefix = match.group(1)
        value = match.group(2)
        sanitized_value = sanitize_base64(value)
        # Replace in the content
        new_content = new_content.replace(value, sanitized_value + '\n  ')

# Clean up extra spaces at the end of lines if any
new_content = re.sub(r' +$', '', new_content, flags=re.M)

with open(file_path, 'w', encoding='utf-8') as f:
    f.write(new_content)

print("Sanitization complete.")
