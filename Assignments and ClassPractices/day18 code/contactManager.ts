// Step 1: Define the Contact interface
interface Contact {
  id: number;
  name: string;
  email: string;
  phone: string;
}

// Step 2: Implement the ContactManager class
class ContactManager {
  private contacts: Contact[] = [];

  // Add a contact
  addContact(contact: Contact): void {
    this.contacts.push(contact);
    console.log(`✅ Contact with ID ${contact.id} added successfully.`);
  }

  // View all contacts
  viewContacts(): Contact[] {
    return this.contacts;
  }

  // Modify a contact
  modifyContact(id: number, updatedContact: Partial<Contact>): void {
    const index = this.contacts.findIndex((c) => c.id === id);
    if (index === -1) {
      console.error(`❌ Contact with ID ${id} not found.`);
      return;
    }

    this.contacts[index] = { ...this.contacts[index], ...updatedContact };
    console.log(`✏️ Contact with ID ${id} modified successfully.`);
  }

  // Delete a contact
  deleteContact(id: number): void {
    const index = this.contacts.findIndex((c) => c.id === id);
    if (index === -1) {
      console.error(`❌ Contact with ID ${id} not found.`);
      return;
    }

    this.contacts.splice(index, 1);
    console.log(`🗑️ Contact with ID ${id} deleted successfully.`);
  }
}

// Step 3: Testing script
const manager = new ContactManager();

// Add contacts
manager.addContact({ id: 1, name: 'Alice', email: 'alice@example.com', phone: '1234567890' });
manager.addContact({ id: 2, name: 'Bob', email: 'bob@example.com', phone: '0987654321' });

// View contacts
console.log("📋 All Contacts:", manager.viewContacts());

// Modify a contact
manager.modifyContact(1, { email: 'alice.new@example.com' });

// Try modifying a non-existent contact
manager.modifyContact(3, { name: 'Charlie' });

// Delete a contact
manager.deleteContact(2);

// Try deleting a non-existent contact
manager.deleteContact(5);

// Final list of contacts
console.log("📋 Final Contacts:", manager.viewContacts());
