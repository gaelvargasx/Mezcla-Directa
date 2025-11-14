using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MezclaDirecta
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtOrdenar_Click(object sender, EventArgs e)
        {
            // 1. Validar la entrada del tamaño del array
            if (!int.TryParse(txtTamaño.Text, out int size) || size <= 0)
            {
                MessageBox.Show("Por favor, ingrese un tamaño de array válido y positivo.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Limpiar los ListBoxes antes de cada ejecución
            lstOriginal.Items.Clear();
            lstOrdenado.Items.Clear();

            // 2. Generar y Copiar el Array
            int[] originalArray = GenerateRandomArray(size);
            int[] arrayToSort = originalArray.ToArray();

            // 3. Mostrar Array Original en el ListBox
            foreach (int item in originalArray)
            {
                lstOriginal.Items.Add(item);
            }

            // 4. Ejecutar el Merge Sort (Llama al método de la clase separada)
            // La clase MergeSortEngine es estática, así que la llamamos directamente.
            MezclaDirecta.MergeSort(arrayToSort);

            // 5. Mostrar Array Ordenado en el otro ListBox
            foreach (int item in arrayToSort)
            {
                lstOrdenado.Items.Add(item);
            }
        }

        private int[] GenerateRandomArray(int size)
        {
            Random rand = new Random();
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                // Genera números aleatorios entre 1 y 100
                array[i] = rand.Next(1, 101);
            }
            return array;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
