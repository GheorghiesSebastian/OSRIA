#!/usr/bin/env python3
import sys
import json
import requests
from concurrent.futures import ThreadPoolExecutor, as_completed
import time
import threading
import os

def generate_variations(full_name, max_variations=50):
    variations = []
    name = full_name.lower().strip()
    parts = name.split()
    
    if len(parts) < 2:
        return [name]
    
    first = parts[0]
    last = parts[1]
    middle = parts[2] if len(parts) > 2 else ""
    
    ordered_variations = []
    
    ordered_variations.append(f"{first}.{last}")
    ordered_variations.append(f"{first}{last}")
    ordered_variations.append(f"{first}_{last}")
    ordered_variations.append(f"{first}-{last}")
    ordered_variations.append(f"{first[0]}.{last}")
    ordered_variations.append(f"{first[0]}{last}")
    ordered_variations.append(f"{last}.{first}")
    ordered_variations.append(f"{last}{first}")
    ordered_variations.append(f"{first}.{last[0]}")
    ordered_variations.append(f"{first}{last[0]}")
    
    for i in range(1, 6):
        ordered_variations.append(f"{first}.{last}{i}")
        ordered_variations.append(f"{first}{last}{i}")
    
    for i in [10, 20, 30, 50, 99]:
        ordered_variations.append(f"{first}.{last}{i}")
        ordered_variations.append(f"{first}{last}{i}")
    
    for year in [1990, 1995, 2000, 2005]:
        ordered_variations.append(f"{first}.{last}{year}")
        ordered_variations.append(f"{first}{last}{year}")
    
    if middle:
        ordered_variations.extend([
            f"{first}.{middle}.{last}",
            f"{first}{middle}{last}",
            f"{first}.{middle[0]}.{last}",
            f"{first[0]}.{middle}.{last}"
        ])
    
    seen = set()
    unique_variations = []
    for var in ordered_variations:
        if var not in seen:
            seen.add(var)
            unique_variations.append(var)
    
    return unique_variations[:max_variations]

def calculate_confidence(site, username, full_name, response_time, status_code, content_length, match_type):
    score = 0
    
    if status_code == 200:
        score += 30
    
    if response_time < 1:
        score += 10
    elif response_time < 2:
        score += 5
    
    if content_length > 50000:
        score += 10
    elif content_length > 10000:
        score += 5
    
    name_parts = full_name.lower().split()
    username_lower = username.lower()
    
    if name_parts[0] in username_lower and name_parts[1] in username_lower:
        score += 30
    elif name_parts[0] in username_lower or name_parts[1] in username_lower:
        score += 15
    
    popular_sites = ["facebook", "instagram", "linkedin", "twitter", "x.com", "tiktok", "youtube"]
    if any(pop in site["name"].lower() for pop in popular_sites):
        score += 20
    
    if match_type == "exact":
        score += 20
    elif match_type == "partial":
        score += 5
    
    return min(100, max(0, score))

def check_site(site, username, full_name):
    try:
        url = site["uri_check"].replace("{account}", username)
        
        headers = {
            "User-Agent": "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36",
            "Accept": "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8"
        }
        
        start_time = time.time()
        response = requests.get(url, headers=headers, timeout=8)
        response_time = time.time() - start_time
        
        content = response.text
        content_length = len(content)
        status_code = response.status_code
        
        e_code = site.get("e_code")
        e_string = site.get("e_string", "")
        m_code = site.get("m_code")
        m_string = site.get("m_string", "")
        
        if m_code and status_code == m_code:
            return None
        if m_string and m_string in content:
            return None
        
        site_confirmed = False
        if e_code and status_code == e_code:
            if not e_string:
                site_confirmed = True
            elif e_string in content:
                site_confirmed = True
        
        if site_confirmed:
            if full_name.lower() in content.lower():
                confidence = calculate_confidence(site, username, full_name, response_time, 
                                                status_code, content_length, "exact")
                return {
                    "site": site["name"],
                    "url": url,
                    "username": username,
                    "confidence": confidence,
                    "match_type": "exact"
                }
            
            parts = full_name.lower().split()
            if len(parts) >= 2:
                if parts[0] in content.lower() and parts[1] in content.lower():
                    confidence = calculate_confidence(site, username, full_name, response_time,
                                                    status_code, content_length, "partial")
                    return {
                        "site": site["name"],
                        "url": url,
                        "username": username,
                        "confidence": confidence,
                        "match_type": "partial"
                    }
        
        return None
        
    except:
        return None

def main():
    if len(sys.argv) < 3:
        return
    
    full_name = sys.argv[1]
    max_variations = int(sys.argv[2])
    json_mode = len(sys.argv) > 3 and sys.argv[3] == "--json"
    
    variations = generate_variations(full_name, max_variations)
    
    try:
        base_dir = os.path.dirname(sys.executable)
        json_path = os.path.join(base_dir, "data.json")

        with open(json_path, "r", encoding="utf-8") as f:
            data = json.load(f)
            sites = data["sites"]
    except:
        return
    
    all_results = []
    lock = threading.Lock()
    
    with ThreadPoolExecutor(max_workers=25) as executor:
        futures = []
        for var in variations:
            for site in sites:
                futures.append(executor.submit(check_site, site, var, full_name))
        
        for future in as_completed(futures):
            result = future.result()
            
            if result:
                with lock:
                    all_results.append(result)
                    if json_mode:
                        print(json.dumps(result), flush=True)
                        sys.stdout.flush()
    
    if json_mode:
        print(json.dumps({"complete": True, "total": len(all_results)}), flush=True)

if __name__ == "__main__":
    main()