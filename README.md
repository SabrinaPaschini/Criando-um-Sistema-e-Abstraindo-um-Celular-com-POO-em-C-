# 🌿 Projeto Smartphone – Herança e Classes Abstratas 📱

## 🍃 Descrição
Este projeto mostra o uso de **classes abstratas**, **herança** e **sobrescrita de métodos** em C#.  
A classe abstrata `Smartphone` funciona como um **modelo geral**, e `Nokia` e `Iphone` são **classes filhas** com suas próprias implementações.

---

## 🌱 Estrutura do Projeto

### **Smartphone (classe abstrata)**
- **Atributos:** `Numero`, `IMEI`, `Modelo`, `Memoria`  
- **Métodos concretos:**  
  - `Ligar()` – simula ligar o smartphone  
  - `ReceberLigacao()` – simula receber uma chamada  
- **Método abstrato:**  
  - `InstalarApp(string nomeapp)` – precisa ser implementado nas classes filhas

### **Nokia (classe filha)**
- Herda `Smartphone`  
- Sobrescreve `InstalarApp(string nomeapp)`  
- Pode usar os métodos concretos da mãe

### **Iphone (classe filha)**
- Herda `Smartphone`  
- Sobrescreve `InstalarApp(string nomeapp)` de forma diferente da Nokia  
- Também pode usar os métodos concretos da mãe

---

## 🎯 Objetivos do Projeto
1. Entender o conceito de **classe abstrata**  
2. Praticar **herança** e reaproveitamento de código  
3. Sobrescrever métodos abstratos usando **override**  
4. Criar objetos das classes filhas e testar seus métodos

---

## 💻 Exemplo de Uso

```csharp
Nokia meuNokia = new Nokia("5555-5555", "99999999", "Modelo 123", 64);
meuNokia.Ligar();
meuNokia.ReceberLigacao();
meuNokia.InstalarApp("WhatsApp");

Iphone iphone14 = new Iphone("6666-6666", "101010101", "Iphone_14", 128);
iphone14.Ligar();
iphone14.ReceberLigacao();
iphone14.InstalarApp("Pinterest");


Ligando do smartphone...
Recebendo ligação do smartphone
Instalando app do Nokia...
Ligando do smartphone...
Recebendo ligação do smartphone
Instalando app no Iphone...
