```mermaid
classDiagram
    Locadora "1" o-- "*" TipoEquipamento : catálogo
    Locadora "1" o-- "*" Contrato : contratos ativos
    TipoEquipamento "1" *-- "*" Equipamento : patrimônio
    Contrato "1" *-- "1..*" Pedido : solicitações
    Pedido "*" --> "1" TipoEquipamento : tipo
    Contrato "0..1" --> "*" Equipamento : itens liberados
    class Locadora {
        -int proximo
        +cadastrarTipo(nome, diaria)
        +cadastrarItem(tipo, patrimonio, avariado)
        +registrar(cliente, saida, retorno, pedidos) Contrato
        +devolver(contrato, avariado)
    }
    class TipoEquipamento {
        +int Id
        +string Nome
        +decimal Diaria
        +List~Equipamento~ Itens
        -Queue~Equipamento~ disponiveis
        +adicionar(patrimonio, avariado)
        +retirar() Equipamento
        +receber(item, avariado)
    }
    class Equipamento {
        +string Patrimonio
        +bool Avariado
        +bool Locado
    }
    class Contrato {
        +int Numero
        +string Cliente
        +DateTime Saida
        +DateTime Retorno
        +bool Liberado
        +Stack~Equipamento~ Itens
        +int Dias
        +decimal Total
        +liberar()
    }
    class Pedido {
        +int Quantidade
    }
```
