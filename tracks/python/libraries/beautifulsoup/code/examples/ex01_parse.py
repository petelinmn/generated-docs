"""Example: parse a product list and a table from static HTML.

Module: python/libraries/beautifulsoup (basics)
Run: uv run python examples/ex01_parse.py
"""

from bs4 import BeautifulSoup

HTML = """
<ul id="products">
  <li class="item"><a href="/p/1">Tea</a> <span class="price">3.50</span></li>
  <li class="item"><a href="/p/2">Coffee</a> <span class="price">5.00</span></li>
</ul>
<table><tr><th>name</th><th>qty</th></tr><tr><td>nut</td><td>10</td></tr><tr><td>bolt</td><td>4</td></tr></table>
"""


def products(html: str) -> list[dict]:
    soup = BeautifulSoup(html, "html.parser")
    return [
        {"name": li.a.get_text(strip=True), "url": li.a["href"], "price": float(li.select_one(".price").get_text())}
        for li in soup.select("li.item")
    ]


def table_rows(html: str) -> list[dict]:
    table = BeautifulSoup(html, "html.parser").find("table")
    headers = [th.get_text(strip=True) for th in table.find_all("th")]
    return [dict(zip(headers, (td.get_text(strip=True) for td in tr.find_all("td")))) for tr in table.find_all("tr") if tr.find("td")]


if __name__ == "__main__":
    print(products(HTML))
    print(table_rows(HTML))
