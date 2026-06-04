import re

file_path = r'KubernetesLTI.Core\kubeconfig.yaml'

with open(file_path, 'r', encoding='utf-8', errors='ignore') as f:
    lines = f.readlines()

new_lines = []
for line in lines:
    if 'certificate-authority-data:' in line:
        parts = line.split(':', 1)
        clean_val = re.sub(r'[^A-Za-z0-9+/=]', '', parts[1])
        new_lines.append(f"    certificate-authority-data: {clean_val}\n")
    elif 'client-certificate-data:' in line:
        parts = line.split(':', 1)
        clean_val = re.sub(r'[^A-Za-z0-9+/=]', '', parts[1])
        new_lines.append(f"    client-certificate-data: {clean_val}\n")
    elif 'client-key-data:' in line:
        parts = line.split(':', 1)
        clean_val = re.sub(r'[^A-Za-z0-9+/=]', '', parts[1])
        new_lines.append(f"    client-key-data: {clean_val}\n")
    else:
        new_lines.append(line)

with open(file_path, 'w', encoding='utf-8') as f:
    f.writelines(new_lines)

print("Line-by-line sanitization complete.")
