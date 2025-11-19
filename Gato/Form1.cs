using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gato
{
    public partial class Form1 : Form
    {
        private Button[,] botones = new Button[3, 3];
        private char[,] tablero = new char[3, 3];
        private char turno = 'X';
        private bool contraIA = false;
        private bool juegoTerminado = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxModo.SelectedIndex = 0;
            InicializarTablero();
            comboBoxModo.SelectedIndexChanged += ComboBoxModo_SelectedIndexChanged;
        }

        private void InicializarTablero()
        {
            tableLayoutPanel1.Controls.Clear();
            for (int fila = 0; fila < 3; fila++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Button btn = new Button();
                    btn.Dock = DockStyle.Fill;
                    btn.Font = new Font(FontFamily.GenericSansSerif, 32, FontStyle.Bold);
                    btn.Tag = new Point(fila, col);
                    btn.Click += Boton_Click;
                    botones[fila, col] = btn;
                    tablero[fila, col] = '\0';
                    tableLayoutPanel1.Controls.Add(btn, col, fila);
                }
            }
            turno = 'X';
            juegoTerminado = false;
            labelEstado.Text = "Turno: X";
        }

        private void Boton_Click(object sender, EventArgs e)
        {
            if (juegoTerminado) return;
            Button btn = sender as Button;
            Point p = (Point)btn.Tag;
            if (tablero[p.X, p.Y] != '\0') return;

            btn.Text = turno.ToString();
            tablero[p.X, p.Y] = turno;

            var ganadores = VerificarGanador(turno);
            if (ganadores != null)
            {
                ColorearGanadores(ganadores);
                labelEstado.Text = $"¡Ganó {turno}!";
                juegoTerminado = true;
                return;
            }
            if (TableroLleno())
            {
                labelEstado.Text = "¡Empate!";
                juegoTerminado = true;
                return;
            }

            CambiarTurno();
    
            if (contraIA && turno == 'O' && !juegoTerminado)
            {
                JugarIA();
            }
        }

        private void CambiarTurno()
        {
            turno = (turno == 'X') ? 'O' : 'X';
            labelEstado.Text = $"Turno: {turno}";
        }

        private void ComboBoxModo_SelectedIndexChanged(object sender, EventArgs e)
        {
            contraIA = comboBoxModo.SelectedIndex == 1;
            buttonReiniciar.PerformClick();
        }

        private void buttonReiniciar_Click(object sender, EventArgs e)
        {
            InicializarTablero();
        }

        private Point[] VerificarGanador(char jugador)
        {
            // Filas
            for (int i = 0; i < 3; i++)
                if (tablero[i, 0] == jugador && tablero[i, 1] == jugador && tablero[i, 2] == jugador)
                    return new[] { new Point(i, 0), new Point(i, 1), new Point(i, 2) };
            // Columnas
            for (int i = 0; i < 3; i++)
                if (tablero[0, i] == jugador && tablero[1, i] == jugador && tablero[2, i] == jugador)
                    return new[] { new Point(0, i), new Point(1, i), new Point(2, i) };
            // Diagonal principal
            if (tablero[0, 0] == jugador && tablero[1, 1] == jugador && tablero[2, 2] == jugador)
                return new[] { new Point(0, 0), new Point(1, 1), new Point(2, 2) };
            // Diagonal secundaria
            if (tablero[0, 2] == jugador && tablero[1, 1] == jugador && tablero[2, 0] == jugador)
                return new[] { new Point(0, 2), new Point(1, 1), new Point(2, 0) };
            return null;
        }

        private bool TableroLleno()
        {
            foreach (var c in tablero)
                if (c == '\0') return false;
            return true;
        }

        // IA básica: busca ganar, bloquear, o elige la primera casilla libre
        private void JugarIA()
        {
            Point? mejorJugada = BuscarMejorJugada('O');
            if (mejorJugada == null)
                mejorJugada = BuscarMejorJugada('X');
            if (mejorJugada == null)
                mejorJugada = BuscarPrimeraLibre();

            if (mejorJugada != null)
            {
                int x = mejorJugada.Value.X;
                int y = mejorJugada.Value.Y;
                botones[x, y].PerformClick();
            }
        }

        private Point? BuscarMejorJugada(char jugador)
        {
            for (int fila = 0; fila < 3; fila++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (tablero[fila, col] == '\0')
                    {
                        tablero[fila, col] = jugador;
                        bool gana = VerificarGanador(jugador) != null;
                        tablero[fila, col] = '\0';
                        if (gana) return new Point(fila, col);
                    }
                }
            }
            return null;
        }

        private Point? BuscarPrimeraLibre()
        {
            for (int fila = 0; fila < 3; fila++)
                for (int col = 0; col < 3; col++)
                    if (tablero[fila, col] == '\0')
                        return new Point(fila, col);
            return null;
        }

        private void ColorearGanadores(Point[] ganadores)
        {
            foreach (var p in ganadores)
            {
                botones[p.X, p.Y].BackColor = Color.LimeGreen;
            }
        }
    }
}
