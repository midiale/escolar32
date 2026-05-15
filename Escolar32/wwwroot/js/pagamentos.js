document.addEventListener('DOMContentLoaded', function () {

    document.querySelectorAll('.form-check-input').forEach(checkbox => {

        checkbox.addEventListener('change', function () {

            const alunoId = this.dataset.id;
            const mes = this.dataset.mes;
            const valor = this.checked;

            const dadosPagamento = {
                alunoId: alunoId,
                campo: mes,
                valor: valor
            };

            fetch('/Admin/Admin/AtualizarPagamento', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(dadosPagamento)

            })
                .then(response => {
                    if (!response.ok) {
                        alert('Erro ao atualizar pagamento');
                    }

                    location.reload();
                });

        });

    });

});
