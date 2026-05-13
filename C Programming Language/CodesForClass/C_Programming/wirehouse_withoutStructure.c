
#include<stdio.h>

float Acircle=0,Arec=0,Acube=0;
int Ids[100];
int Types[100]; 
float circleDiameters[100];
float rectangleHeights[100];
float rectangleWidths[100];
float cubeHeights[100];
float cubeWidths[100];
float cubeDepths[100];
int shapeCount = 0,totalCircle=0,totalrec=0,totalCube=0;


void addCircle() {
      printf("What is the diameter: ");
      scanf("%f", &circleDiameters[shapeCount]);
      Ids[shapeCount] = shapeCount + 1;
      Types[shapeCount] = 1; 
      shapeCount++;
      Acircle+=3.1316*circleDiameters[shapeCount]*circleDiameters[shapeCount]/4;
      totalCircle++;
    }

    void addRectangle() {
        printf("Add a rectangle? write height and width= ");
        scanf("%f%f", &rectangleHeights[shapeCount],&rectangleWidths[shapeCount]);
        Ids[shapeCount] = shapeCount + 1;
        Types[shapeCount] = 2; 
        shapeCount++;
        Arec+=rectangleHeights[shapeCount]*rectangleWidths[shapeCount];
        totalrec++;
      }

      void addCube() {
        printf("Add a Cube? write height and width and depth= ");
        scanf("%f%f%f", &cubeHeights[shapeCount],&cubeWidths[shapeCount],&cubeDepths[shapeCount]);
        Ids[shapeCount] = shapeCount + 1;
        Types[shapeCount] = 3; 
        shapeCount++;
        float a=cubeHeights[shapeCount];
        float b=cubeWidths[shapeCount];
        float c=cubeDepths[shapeCount];
        Acube+=2*((a*b)+(b*c)+(a*c));
        totalCube++;
      }
    
      void listItems() {
        printf("your list is : \n");
        for (int i = 0; i < shapeCount; i++) {
          printf("%d\t", Ids[i]);
          if (Types[i] == 1) {
            printf("Circle\t%.2f\n", circleDiameters[i]);
          } else if (Types[i] == 2) {
            printf("Rectan\t%.2f x %.2f\n", rectangleHeights[i], rectangleWidths[i]);
          } else if (Types[i] == 3) {
            printf("Cube  \t%.2f x %.2f x %.2f\n", cubeHeights[i], cubeWidths[i], cubeDepths[i]);
          }
        }
      }

      void getStatistics(){
        float totalarea=totalCircle+totalCube+totalrec;
        printf("\nTotal shapes: %d\n", shapeCount-1);
        printf("Total number of Rectangles: %d\n", totalrec);
        printf("Total number of Circles: %d\n", totalCircle);
        printf("Total number of Cubes: %d\n", totalCube);
        printf("Total area: %.2f\n", totalarea);
      
        float fraction=100/totalarea;
        printf("In percent: \n");
        printf("The total area occupied by rectangles:%f \n",fraction*totalrec);
        printf("The total area occupied by circles:%f\n",fraction*totalCircle);
        printf("The total area occupied by rectangles:%f\n",fraction*totalCube);
      
      }



int main(){
    int onClick;
    do {
        printf("\n Your choice: \n");
        printf("1.Add a Circle\n");
        printf("2.add a Rectangle\n");
        printf("3.add a Cube\n");
        printf("4.List Items\n");
        printf("5.get Statistics\n");
        printf("6. Exit\n");
        printf("which one? : ");
        scanf("%d", &onClick);
    
        switch (onClick) {
        case 1:
          addCircle();
          break;
        case 2:
          addRectangle();
          break;
        case 3:
          addCube();
          break;
        case 4:
          listItems();
          break;
        case 5:
          getStatistics();
          break;
        case 6:
          printf("Exiting program.\n");
          return 0;
          break;
        }
      } while (onClick != 6);
    
      return 0;
    }