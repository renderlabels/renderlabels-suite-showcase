#include <iostream>
#include <string>
#include "cleanxml.h"

int main() {
    std::string xml = "<order id=\"ORD-2026\"><item sku=\"SDK-01\" qty=\"3\"/></order>";
    std::string xp = "sum(//item/@qty)";
    char* res = cleanxml_xpath_json(reinterpret_cast<const uint8_t*>(xml.data()), xml.size(), reinterpret_cast<const uint8_t*>(xp.data()), xp.size(), 31);
    if (res) { std::cout << "CleanXML C++ XPath: " << res << "\n"; cleanxml_free_string(res); }
    return 0;
}
