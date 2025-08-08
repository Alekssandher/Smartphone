# 📱 Projeto Smartphone - Desafio POO

Um projeto em C# que demonstra conceitos de Programação Orientada a Objetos (POO) através de um sistema de simulação de smartphones.

## 🎯 Objetivo

Este projeto implementa um sistema que simula diferentes tipos de smartphones (iPhone e Nokia) utilizando conceitos fundamentais de POO como:

- **Herança**: Classes específicas herdam da classe base `Smartphone`
- **Abstração**: Classe abstrata `Smartphone` define comportamentos comuns
- **Polimorfismo**: Implementação específica do método `InstalarAplicativo` para cada marca

## 🛠️ Tecnologias Utilizadas

- **C# (.NET 9.0)**
- **Console Application**

## 📁 Estrutura do Projeto

```
📦 Smartphone/
├── 📂 Models/
│   ├── 📄 Smartphone.cs      # Classe abstrata base
│   ├── 📄 Iphone.cs          # Implementação específica do iPhone
│   └── 📄 Nokia.cs           # Implementação específica do Nokia
├── 📄 Program.cs             # Programa principal com menu interativo
├── 📄 Smartphone.csproj      # Configurações do projeto
├── 📄 Smartphone.sln         # Solução do Visual Studio
└── 📄 .gitignore            # Arquivos ignorados pelo Git
```

## ⚡ Funcionalidades

O sistema oferece um menu interativo com as seguintes opções:

1. **Criar iPhone** - Instancia um smartphone iPhone
2. **Criar Nokia** - Instancia um smartphone Nokia  
3. **Ver informações** - Exibe dados do celular (modelo, número, memória, IMEI)
4. **Instalar aplicativo** - Simula instalação de apps (comportamento específico por marca)
5. **Fazer ligação** - Simula uma ligação saindo
6. **Receber ligação** - Simula recebimento de chamada

## 🎮 Como Executar

### Pré-requisitos
- .NET 9.0 SDK instalado

### Passos
1. Clone o repositório
2. Navegue até a pasta do projeto
3. Execute o comando:
   ```bash
   dotnet run
   ```

## 💡 Conceitos Demonstrados

### Classe Abstrata (`Smartphone`)
- Define propriedades comuns: `Numero`, `Imei`, `Memoria`, `Modelo`
- Implementa métodos concretos: `MostrarInformacoes()`, `Ligar()`, `ReceberLigacao()`
- Declara método abstrato: `InstalarAplicativo()` (deve ser implementado pelas classes filhas)
- Gera IMEI automaticamente com 15 dígitos aleatórios

### Herança e Polimorfismo
- **iPhone** e **Nokia** herdam de `Smartphone`
- Cada classe implementa `InstalarAplicativo()` de forma específica
- Demonstra como diferentes objetos respondem ao mesmo método de maneiras distintas

## 🔧 Exemplo de Uso

```csharp
// Criando um iPhone
Smartphone meuIphone = new Iphone("11999999999", 128, "iPhone 15");

// Instalando um app (polimorfismo em ação)
meuIphone.InstalarAplicativo("WhatsApp");
// Output: "Instalando o aplicativo "WhatsApp" no iPhone modelo iPhone 15."
```

## 📋 Recursos Implementados

- ✅ Geração automática de IMEI
- ✅ Interface de usuário com menu interativo
- ✅ Validação de entrada do usuário
- ✅ Feedback visual com emojis
- ✅ Simulação de tempo para ligações
- ✅ Herança e polimorfismo bem estruturados

---

*Projeto desenvolvido como desafio de Programação Orientada a Objetos em C#*