# Validador-CPF

Este programa em **C# Console App** valida CPFs de forma automática. Ele confere se o CPF informado é válido, verificando os **dígitos verificadores** e garantindo que o formato esteja correto.

---

💡 **Como funciona**

1. O usuário informa o CPF no formato `111.444.777-35` ou `11144477735`.  
2. O programa remove pontos e traços, garantindo que restem apenas 11 números.  
3. Verifica se todos os caracteres são dígitos e se todos os números não são iguais.  
4. Calcula os dois dígitos verificadores usando a regra oficial do CPF.  
5. Compara os dígitos informados com os dígitos calculados para determinar se o CPF é válido.

---

🖥️ **Como testar**

1. Copie todo o código abaixo para um arquivo com extensão `.cs`.  
2. Abra no Visual Studio ou qualquer IDE que suporte C# Console App.  
3. Compile e execute o programa.  
4. Digite um CPF válido ou inválido para ver a validação em ação.  
5. O programa permite validar múltiplos CPFs sem precisar reiniciar.

> Experimente CPFs com formatos diferentes, como com ou sem pontos e traço, para conferir a robustez da validação.
