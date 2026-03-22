// instanciar o objeto nokia que é um smartphone. 

using projetos.Models;

Nokia meuNokia = new Nokia("5555-5555", "99999999", "Modelo 123", 64); 

meuNokia.InstalarApp("Whatsapp");
meuNokia.ReceberLigacao();
meuNokia.Ligar();


Iphone iphone14 = new Iphone ("6666-6666", "101010101","Iphone_14", 128);

iphone14.InstalarApp("Pinterest");
iphone14.ReceberLigacao();
iphone14.Ligar();

