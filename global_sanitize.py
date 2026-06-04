import os
import re

def sanitize_file(file_path):
    print(f"Sanitizing: {file_path}")
    with open(file_path, 'r', encoding='utf-8', errors='ignore') as f:
        lines = f.readlines()
    
    new_lines = []
    for line in lines:
        if 'certificate-authority-data:' in line or 'client-certificate-data:' in line or 'client-key-data:' in line:
            parts = line.split(':', 1)
            # Remove 'header', 'åŽ¢', and any non-Base64 characters
            clean_val = parts[1].replace('header', '').replace('åŽ¢', '')
            clean_val = re.sub(r'[^A-Za-z0-9+/=]', '', clean_val)
            new_lines.append(f"{parts[0]}: {clean_val}\n")
        else:
            new_lines.append(line)
            
    with open(file_path, 'w', encoding='utf-8') as f:
        f.writelines(new_lines)

# Find all kubeconfig.yaml files
for root, dirs, files in os.walk('.'):
    for file in files:
        if file.lower() == 'kubeconfig.yaml':
            sanitize_file(os.path.join(root, file))

print("Project-wide sanitization complete.")
