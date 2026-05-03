#!/usr/bin/env python3
import sys
import json
import requests
from concurrent.futures import ThreadPoolExecutor, as_completed
import time
import threading
import os

# functia asta genereaza variatii de nume de utilizator
# am incercat sa acopar cat mai multe posibilitati
def generate_variations(full_name, max_variations=250):
    variations = []
    name = full_name.lower().strip()
    parts = name.split()
    
    if len(parts) < 2:
        return [name]
    
    first = parts[0]
    last = parts[1]
    middle = parts[2] if len(parts) > 2 else ""
    
    first_initial = first[0]
    last_initial = last[0]
    initials = f"{first_initial}{last_initial}"
    
    ordered_variations = []
    
    # variatiile de baza - astea sunt cele mai comune
    ordered_variations.append(f"{first} {last}")  # cu spatiu
    ordered_variations.append(f"{first}.{last}")
    ordered_variations.append(f"{first}{last}")
    ordered_variations.append(f"{first}_{last}")
    ordered_variations.append(f"{first}-{last}")
    ordered_variations.append(f"{first_initial}.{last}")
    ordered_variations.append(f"{first_initial}{last}")
    ordered_variations.append(f"{last}.{first}")
    ordered_variations.append(f"{last}{first}")
    ordered_variations.append(f"{first}.{last_initial}")
    ordered_variations.append(f"{first}{last_initial}")
    
    # simboluri - pentru ca lumea pune tot felul de caractere
    symbols = ['.', '_', '-', '~', '*', '•', '·', '♦', '♠', '♣', '♥', '★', '☆', '♪', '♫']
    
    for sym in symbols[:8]:  # primele 8 simboluri
        ordered_variations.append(f"{first}{sym}{last}")
        ordered_variations.append(f"{first_initial}{sym}{last}")
        ordered_variations.append(f"{first}{sym}{last_initial}")
        ordered_variations.append(f"{initials}{sym}{initials}")
    
    # wrapping cu simboluri - gen ★andreea★
    for sym in ['★', '☆', '♥', '♡', '*', '~']:
        ordered_variations.append(f"{sym}{first}{last}{sym}")
        ordered_variations.append(f"{sym}{first} {last}{sym}")
        ordered_variations.append(f"{sym}{sym}{first}{last}{sym}{sym}")
    
    # paranteze si alte chestii
    brackets = [('(', ')'), ('[', ']'), ('{', '}'), ('<', '>'), ('「', '」'), ('【', '】')]
    for open_b, close_b in brackets:
        ordered_variations.append(f"{open_b}{first}{last}{close_b}")
        ordered_variations.append(f"{open_b}{first} {last}{close_b}")
        ordered_variations.append(f"{open_b}{first}{close_b}{open_b}{last}{close_b}")
    
    # doar initialele - gen as, as., _as, etc
    ordered_variations.append(initials)
    ordered_variations.append(f"{initials}.")
    ordered_variations.append(f".{initials}")
    ordered_variations.append(f"{initials}_")
    ordered_variations.append(f"_{initials}")
    ordered_variations.append(f"{initials}__")
    ordered_variations.append(f"__{initials}")
    
    # litere duble/triple - gen aaandreea, andreeaa
    ordered_variations.append(f"{first}{first_initial}{last}")
    ordered_variations.append(f"{first}{last}{last_initial}")
    ordered_variations.append(f"{first_initial}{first_initial}{last}")
    ordered_variations.append(f"{first_initial}{first_initial}{first_initial}{last}")
    
    # inlocuim vocalele cu x - pentru nume edgy
    def replace_vowels_with_x(text):
        vowels = "aeiou"
        return ''.join(['x' if c in vowels else c for c in text])
    
    ordered_variations.append(replace_vowels_with_x(first + last))
    ordered_variations.append(replace_vowels_with_x(first) + " " + last)
    
    # scoatem vocalele complet - gen ndrstr
    def remove_vowels(text):
        vowels = "aeiou"
        return ''.join([c for c in text if c not in vowels])
    
    ordered_variations.append(remove_vowels(first + last))
    ordered_variations.append(remove_vowels(first) + " " + last)
    
    # variatii cu litere mari/mici
    ordered_variations.append(first.capitalize() + " " + last.capitalize())
    ordered_variations.append(first.upper() + " " + last.upper())
    ordered_variations.append((first + last).upper())
    ordered_variations.append((first + last).lower())
    
    # alternanta gen AnDrEeA
    def alternating_caps(text):
        return ''.join([c.upper() if i % 2 == 0 else c.lower() for i, c in enumerate(text)])
    
    ordered_variations.append(alternating_caps(first + last))
    
    # xX nume Xx - clasicul
    ordered_variations.append(f"xX{first}{last}Xx")
    ordered_variations.append(f"Xx{first} {last}xX")
    ordered_variations.append(f"<{first}{last}>")
    ordered_variations.append(f"<{first} {last}>")
    ordered_variations.append(f"~{first} {last}~")
    
    # prefixe si sufixe comune
    prefixes = ["the", "official", "real", "mr", "ms", "dr", "king", "queen", "its", "not"]
    suffixes = ["official", "real", "xo", "lol", "vibes", "core", "gang", "nation", "hq", "tv", "bot", "ai", "af"]
    
    for prefix in prefixes:
        ordered_variations.append(f"{prefix}{first}{last}")
        ordered_variations.append(f"{prefix} {first} {last}")
    
    for suffix in suffixes:
        ordered_variations.append(f"{first}{last}{suffix}")
        ordered_variations.append(f"{first} {last} {suffix}")
    
    # amana 
    aesthetic = ["ghost", "shadow", "void", "midnight", "moon", "star", "nova", "glitch", "angel", "devil"]
    
    for word in aesthetic:
        ordered_variations.append(f"{word}{first}{last}")
        ordered_variations.append(f"{word} {first} {last}")
        ordered_variations.append(f"{first}{last}{word}")
    
    for i in [1, 2, 3, 4, 5, 7]:
        ordered_variations.append(f"{first}{last}{i}")
        ordered_variations.append(f"{first}.{last}{i}")
        ordered_variations.append(f"{first} {last}{i}")
        ordered_variations.append(f"{initials}{i}")
    
    # 67676767
    for i in [7, 13, 21, 69, 420, 666, 777, 888, 999]:
        ordered_variations.append(f"{first}{last}{i}")
        ordered_variations.append(f"{initials}{i}")
    
    for year in [1990, 1995, 1998, 2000, 2001, 2002, 2003, 2004, 2005]:
        ordered_variations.append(f"{first}{last}{year}")
        ordered_variations.append(f"{first} {last}{year}")
    
    # vrajeala
    locations = ["nyc", "la", "london", "uk", "us", "eu"]
    for loc in locations:
        ordered_variations.append(f"{first}{last}{loc}")
        ordered_variations.append(f"{first} {last} {loc}")
    
    #litere in loc de numere
    leet_map = {'a': '4', 'e': '3', 'i': '1', 'o': '0', 's': '5', 't': '7'}
    
    def to_leet(text):
        result = ''
        for c in text.lower():
            if c in leet_map:
                result += leet_map[c]
            else:
                result += c
        return result
    
    ordered_variations.append(to_leet(first + last))
    ordered_variations.append(to_leet(first) + " " + last)
    
    # gen aerdna
    ordered_variations.append(first[::-1] + last)
    ordered_variations.append(first + last[::-1])
    ordered_variations.append(first[::-1] + " " + last)
    
    # @andreea
    ordered_variations.append(f"@{first}{last}")
    ordered_variations.append(f"{first}{last}@")
    ordered_variations.append(f"@{first}.{last}")
    ordered_variations.append(f"@{first}_{last}")
    
    # ftw, lvr, fan
    ordered_variations.append(f"{first}{last}ftw")
    ordered_variations.append(f"{first}{last}lvr")
    ordered_variations.append(f"{first}{last}fan")
    ordered_variations.append(f"ilove{first}{last}")
    
    # .nume.
    ordered_variations.append(f".{first}.{last}.")
    ordered_variations.append(f"_{first}_{last}_")
    ordered_variations.append(f"-{first}-{last}-")
    
    # diez 
    ordered_variations.append(f"{first}{last}#1")
    ordered_variations.append(f"{first}{last} #1")
    
    if middle:
        ordered_variations.extend([
            f"{first}.{middle}.{last}",
            f"{first}{middle}{last}",
            f"{first}.{middle[0]}.{last}",
            f"{first[0]}.{middle}.{last}",
            f"{first} {middle} {last}"
        ])
    
    # scoate drq duplicatele
    seen = set()
    unique_variations = []
    for var in ordered_variations:
        if var not in seen:
            seen.add(var)
            unique_variations.append(var)
    
    return unique_variations[:max_variations]

#vrajeala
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
        response = requests.get(url, headers=headers, timeout=(5, 25))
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
        print("folosire: script.py 'nume complet' numar_variati [--json]")
        return
    
    full_name = sys.argv[1]
    max_variations = int(sys.argv[2])
    json_mode = len(sys.argv) > 3 and sys.argv[3] == "--json"
    
    variations = generate_variations(full_name, max_variations)
    
    # 731-4 sau 5
    try:
        base_dir = os.path.dirname(sys.executable)
        json_path = os.path.join(base_dir, "data.json")

        with open(json_path, "r", encoding="utf-8") as f:
            data = json.load(f)
            sites = data["sites"]
    except Exception as e:
        print(f"eroare la citirea data.json: {e}")
        return
    
    all_results = []
    lock = threading.Lock()
    
    # 25 maxim sigur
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