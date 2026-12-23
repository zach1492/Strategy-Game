public class TestCardLinkedList {
    public static void main(String[] args) {
        // Create a new linked list
        CardLinkedList list = new CardLinkedList();

        // Create some cards
        Card c1 = new Card(1, "Clubs");
        Card c2 = new Card(1, "Diamonds");
        Card c3 = new Card(1, "Hearts");
        Card c4 = new Card(2, "Spades");

        // Add cards to the list
        list.add(c1);
        list.add(c2);
        list.add(c3);
        list.add(c4);

        System.out.println("Initial list:");
        list.print();  // Should print: 2 of Spades, 1 of Hearts, 1 of Diamonds, 1 of Clubs

        // Test getLength
        System.out.println("Length: " + list.getLength()); // 4

        // Test hasCard
        System.out.println("Has 1 of Diamonds? " + list.hasCard(c2)); // true
        System.out.println("Has 3 of Clubs? " + list.hasCard(new Card(3, "Clubs"))); // false

        // Test getCardAt
        System.out.println("Card at index 2: " + list.getCardAt(2).print()); // 1 of Diamonds

        // Test remove (middle)
        System.out.println("\nRemoving 1 of Hearts...");
        list.remove(c3);
        list.print(); // 2 of Spades, 1 of Diamonds, 1 of Clubs

        // Test remove (head)
        System.out.println("\nRemoving 2 of Spades...");
        list.remove(c4);
        list.print(); // 1 of Diamonds, 1 of Clubs

        // Test remove (tail)
        System.out.println("\nRemoving 1 of Clubs...");
        list.remove(c1);
        list.print(); // 1 of Diamonds

        // Test remove (nonexistent)
        System.out.println("\nRemoving 5 of Hearts (not in list)...");
        list.remove(new Card(5, "Hearts"));
        list.print(); // 1 of Diamonds (unchanged)

        // Test isEmpty
        System.out.println("Is list empty? " + list.isEmpty()); // false

        // Remove last remaining card
        list.remove(c2);
        list.print(); // (nothing)
        System.out.println("Is list empty now? " + list.isEmpty()); // true
    }
}